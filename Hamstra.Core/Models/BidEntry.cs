namespace Hamstra.Core.Models;

public record BidEntry(
	int Id,
	int UserId,
	LightUser Bidder,
	decimal Amount,
	DateTime CreatedAt
);