namespace Hamstra.Core.Models;

public record LightAuction(
	int Id,
	string Name,
	string CategoryName,
	AuctionStatus Status,
	string SellerUsername,
	decimal StartBid,
	decimal? HighestBid,
	decimal? BuyoutPrice,
	DateTime EndDate
);