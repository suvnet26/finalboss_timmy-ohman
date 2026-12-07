namespace Hamstra.Core.Models;

public class BidEntry
{
	public int Id { get; set; }
	public int UserId { get; set; }
	public decimal Amount { get; set; }
	public DateTime CreatedAt { get; set; }

	public LightUser? Bidder { get; set; }
}