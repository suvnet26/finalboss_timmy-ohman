namespace Hamstra.Core.Models;

public record AddBidRequest(
	int auctionId,
	decimal amount,
	LightUser bidder,
	DateTime createdAt
);