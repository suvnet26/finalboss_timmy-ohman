namespace Hamstra.Core.Models;

public record CreateAuctionRequest(
	int SellerId,
	int StatusId,
	int CategoryId,
	string Name,
	string Description,
	decimal StartBid,
	decimal? BuyoutPrice,
	DateTime StartDate,
	DateTime EndDate
);