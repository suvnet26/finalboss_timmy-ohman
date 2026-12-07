namespace Hamstra.Core.Models;

public record PlaceBidRequest(
	int AuctionId,
	int UserId,
	decimal Amount
);