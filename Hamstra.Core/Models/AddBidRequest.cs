namespace Hamstra.Core.Models;

public class AddBidRequest
{
	public int AuctionId { get; set; }
	public decimal Amount { get; set; }
	public LightUser Bidder { get; set; }
	public DateTime CreatedAt { get; set; }


	public AddBidRequest(
	int auctionId,
	decimal amount,
	LightUser bidder,
	DateTime createdAt
)
	{
		AuctionId = auctionId;
		Amount = amount;
		Bidder = bidder;
		CreatedAt = createdAt;
	}
}