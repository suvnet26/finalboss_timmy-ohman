using Dapper;
using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Core.Data;

// It's dumb and unsafe to leave a backdoor system open like this. 
// A tired or inexperienced porogrammer could easily use this by accident.
// The propper way would probably be to use some kind of factory class that holds
// all dependencies or something. I won't even speculate because it's out of scope.
// I know this is bad.

/// <remarks>
/// This class is not for external consumption! Use <c>AuctionService</c> instead!
/// </remarks>
public class SqlAuctionRepository(SqlDBConnector _database) : IAuctionRepository
{

	// Taking a lot of inspo from: 
	// https://github.com/VonRiddarn/Utemorgon/blob/main/UtemorgonPOS.Core/src/Data/Data.Orders.cs
	public LightAuction[] GetAll()
	{
		using var db = _database.CreateConnection();

		const string query = """
            SELECT a.*, su.*, c.*, b.*, bu.*
            FROM Auction a
            JOIN User su ON su.Id = a.SellerId
            JOIN Category c ON c.Id = a.CategoryId
            LEFT JOIN Bid b ON b.AuctionId = a.Id
            LEFT JOIN User bu ON bu.Id = b.UserId
            ORDER BY a.EndDate ASC;
        """;

		Dictionary<int, Auction> auctionDict = [];
		HashSet<int> seenBids = [];

		db.Query<Auction, LightUser, Category, Bid, LightUser, Auction>(
					query,
					(auction, seller, category, bid, bidder) =>
					{
						if (!auctionDict.TryGetValue(auction.Id, out var currentAuction))
						{
							currentAuction = auction;
							currentAuction.SellerId = seller.Id;
							currentAuction.Seller = seller;
							currentAuction.StatusId = auction.StatusId;
							currentAuction.CategoryId = category.Id;
							currentAuction.Category = category.Name;
							auctionDict.Add(currentAuction.Id, currentAuction);
						}

						if (bid is not null && seenBids.Add(bid.Id))
						{
							bid.Bidder = bidder;
							bid.AuctionId = currentAuction.Id;
							currentAuction.Bids.Add(bid);
						}

						return currentAuction;
					},
					splitOn: "Id"
				);

		return [.. auctionDict.Values.Select(a => new LightAuction(
			a.Id,
			a.Name,
			a.Category ?? "Uncategorized",
			a.Status,
			a.Seller?.Username ?? "[Unknown]",
			a.StartBid,
			a.HighestBid?.Amount,
			a.BuyoutPrice,
			a.EndDate
		))];
	}

	public Auction? GetById(int id)
	{
		using var db = _database.CreateConnection();

		// NOTE TO SELF: 
		//		The orderby for the bid amount is because we want bids to be in decending order
		// 		when we apply them to the auction as C# objects. 
		// 		(We're ordering the C# list implicitly by ordering the response)

		const string query = """
            SELECT a.*, u.*, c.*, b.*, bu.*
            FROM Auction a
            JOIN User u ON u.Id = a.SellerId
            JOIN Category c ON c.Id = a.CategoryId
            LEFT JOIN Bid b ON b.AuctionId = a.Id
            LEFT JOIN User bu ON bu.Id = b.UserId
            WHERE a.Id = @id
            ORDER BY b.Amount DESC;
        """;

		Auction? currentAuction = null;
		HashSet<int> seenBids = [];

		db.Query<Auction, LightUser, Category, Bid, LightUser, Auction>(
			query,
			(auction, seller, category, bid, bidder) =>
			{
				if (currentAuction is null)
				{
					currentAuction = auction;
					currentAuction.Seller = seller;
					currentAuction.Category = category.Name;
				}

				if (bid is not null && seenBids.Add(bid.Id))
				{
					bid.Bidder = bidder;
					bid.AuctionId = currentAuction.Id;
					currentAuction.Bids.Add(bid);
				}

				return currentAuction;
			},
			new { id },
			splitOn: "Id"
		);

		return currentAuction;
	}

	public Response<int> AddAuction(Auction request)
	{
		using var db = _database.CreateConnection();

		const string sql = """
			INSERT INTO Auction (SellerId, StatusId, CategoryId, Name, Description, StartBid, BuyoutPrice, StartDate, EndDate, CreatedAt, UpdatedAt)
			VALUES (@SellerId, @StatusId, @CategoryId, @Name, @Description, @StartBid, @BuyoutPrice, @StartDate, @EndDate, @CreatedAt, @UpdatedAt)
			RETURNING Id;
		""";

		try
		{
			var now = DateTime.UtcNow;
			int id = db.ExecuteScalar<int>(sql, new
			{
				request.SellerId,
				request.StatusId,
				request.CategoryId,
				request.Name,
				request.Description,
				request.StartBid,
				request.BuyoutPrice,
				request.StartDate,
				request.EndDate,
				CreatedAt = now,
				UpdatedAt = now
			});

			return new(ResponseStatus.Success, id);
		}
		catch (Exception ex)
		{
			return new(ResponseStatus.Error, -1, ex.Message);
		}
	}

	public Response EndAuction(int id, bool isSold)
	{
		using var db = _database.CreateConnection();

		const string sql = """
			UPDATE Auction 
			SET StatusId = @statusId, EndDate = @endDate
			WHERE Id = @id;
		""";

		db.Execute(sql, new { statusId = isSold ? (int)AuctionStatus.Sold : (int)AuctionStatus.Ended, endDate = DateTime.UtcNow, id });

		return new(ResponseStatus.Success, null);
	}

	public LightAuction[] GetAuctionsByBidder(int userId)
	{
		using var db = _database.CreateConnection();

		/*
			NOTE TO SELF (How WHERE EXISTS works):
				It's just a sub-query that returns a result table with values.
				The SELECT 1 is a shorthand for not caring about the data and just 
				getting something at all. 

				So we just check if there are bids on this auction from the requested user.
				
			Note:
				This is new to me. I have no idea how this affects the query performance.
		*/

		const string query = """
			SELECT a.*, su.*, c.*, b.*, bu.*
				FROM Auction a
				JOIN User su ON su.Id = a.SellerId
				JOIN Category c ON c.Id = a.CategoryId
				LEFT JOIN Bid b ON b.AuctionId = a.Id
				LEFT JOIN User bu ON bu.Id = b.UserId
				WHERE EXISTS (
					SELECT 1 FROM Bid ub 
					WHERE ub.AuctionId = a.Id AND ub.UserId = @userId
				)
			ORDER BY a.EndDate ASC;
			""";

		Dictionary<int, Auction> auctionDict = [];
		HashSet<int> seenBids = [];

		db.Query<Auction, LightUser, Category, Bid, LightUser, Auction>(
			query,
			(auction, seller, category, bid, bidder) =>
			{
				if (!auctionDict.TryGetValue(auction.Id, out var currentAuction))
				{
					currentAuction = auction;
					currentAuction.SellerId = seller.Id;
					currentAuction.Seller = seller;
					currentAuction.StatusId = auction.StatusId;
					currentAuction.CategoryId = category.Id;
					currentAuction.Category = category.Name;
					auctionDict.Add(currentAuction.Id, currentAuction);
				}

				if (bid is not null && seenBids.Add(bid.Id))
				{
					bid.Bidder = bidder;
					bid.AuctionId = currentAuction.Id;
					currentAuction.Bids.Add(bid);
				}

				return currentAuction;
			},
			new { userId },
			splitOn: "Id"
		);

		return [.. auctionDict.Values.Select(a => new LightAuction(
			a.Id,
			a.Name,
			a.Category ?? "Uncategorized",
			a.Status,
			a.Seller?.Username ?? "[Unknown]",
			a.StartBid,
			a.HighestBid?.Amount,
			a.BuyoutPrice,
			a.EndDate
		))];
	}

	public LightAuction[] GetAuctionsBySeller(int userId)
	{
		using var db = _database.CreateConnection();

		const string query = """
			SELECT a.*, su.*, c.*, b.*, bu.*
			FROM Auction a
			JOIN User su ON su.Id = a.SellerId
			JOIN Category c ON c.Id = a.CategoryId
			LEFT JOIN Bid b ON b.AuctionId = a.Id
			LEFT JOIN User bu ON bu.Id = b.UserId
			WHERE a.SellerId = @userId
			ORDER BY a.EndDate ASC;
		""";

		Dictionary<int, Auction> auctionDict = [];
		HashSet<int> seenBids = [];

		db.Query<Auction, LightUser, Category, Bid, LightUser, Auction>(
			query,
			(auction, seller, category, bid, bidder) =>
			{
				if (!auctionDict.TryGetValue(auction.Id, out var currentAuction))
				{
					currentAuction = auction;
					currentAuction.SellerId = seller.Id;
					currentAuction.Seller = seller;
					currentAuction.StatusId = auction.StatusId;
					currentAuction.CategoryId = category.Id;
					currentAuction.Category = category.Name;
					auctionDict.Add(currentAuction.Id, currentAuction);
				}

				if (bid is not null && seenBids.Add(bid.Id))
				{
					bid.Bidder = bidder;
					bid.AuctionId = currentAuction.Id;
					currentAuction.Bids.Add(bid);
				}

				return currentAuction;
			},
			new { userId },
			splitOn: "Id"
		);

		return [.. auctionDict.Values.Select(a => new LightAuction(
			a.Id,
			a.Name,
			a.Category ?? "Uncategorized",
			a.Status,
			a.Seller?.Username ?? "[Unknown]",
			a.StartBid,
			a.HighestBid?.Amount,
			a.BuyoutPrice,
			a.EndDate
		))];
	}
}