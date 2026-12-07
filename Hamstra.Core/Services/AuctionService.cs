using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Core.Services;

public class AuctionService(IAuctionRepository auctionRepo) : IAuctionService
{
	readonly IAuctionRepository _auctionRepo = auctionRepo;

	public Response<Auction?> CreateAuction(CreateAuctionRequest request)
	{
		// I think we could validate some things here, I just don't know what.
		// It kinda feels like a passthrough router as is, but idk what else to do.
		var auction = new Auction()
		{
			SellerId = request.SellerId,
			StatusId = request.StatusId,
			CategoryId = request.CategoryId,
			Name = request.Name,
			Description = request.Description,
			StartBid = request.StartBid,
			BuyoutPrice = request.BuyoutPrice,
			StartDate = request.StartDate,
			EndDate = request.EndDate
		};

		var response = _auctionRepo.AddAuction(auction);

		if (response.Status == ResponseStatus.Success)
		{
			auction.Id = response.Payload;
			return new(response.Status, auction);
		}

		return new(response.Status, null, response.Message);
	}

	public Response EndAuction(int id)
	{
		throw new NotImplementedException();
	}

	public LightAuction[] GetAll(bool includeInactive = false)
		=> [.. _auctionRepo.GetAll().Where(a => IsVisible(a, includeInactive))];

	public Auction? GetById(int id)
		=> _auctionRepo.GetById(id);

	// HELPERS

	static bool IsVisible(LightAuction? auction, bool includeInactive)
		=> auction is not null &&
			auction.Status != AuctionStatus.None &&
			auction.Status != AuctionStatus.Draft &&
			(includeInactive || auction.Status == AuctionStatus.Active);

	public LightAuction[] GetAuctionsByBidder(int userId)
		=> _auctionRepo.GetAuctionsByBidder(userId);

	public LightAuction[] GetAuctionsBySeller(int userId)
		=> _auctionRepo.GetAuctionsBySeller(userId);

	// Might not need this override since each time we call for a specidfic auction
	// The implication is already that we're interersted no matter if it's inactive.
	// static bool IsVisible(Auction? auction, bool includeInactive)
	// 	=> auction is not null &&
	// 		auction.Status != AuctionStatus.None &&
	// 		auction.Status != AuctionStatus.Draft &&
	// 		(includeInactive || auction.Status == AuctionStatus.Active);
}