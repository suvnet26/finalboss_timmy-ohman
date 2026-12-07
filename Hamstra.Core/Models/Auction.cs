using Hamstra.Core.Contracts;
using Hamstra.Core.Models;

public class Auction : IAuditable
{
	public int Id { get; set; }
	public int SellerId { get; set; }
	public AuctionStatus Status { get; set; } = AuctionStatus.None;
	public int CategoryId { get; set; }

	public string Name { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public decimal StartBid { get; set; }
	public decimal? BuyoutPrice { get; set; } = null;

	public DateTime StartDate { get; set; }
	public DateTime EndDate { get; set; }

	public DateTime CreatedAt { get; set; } = DateTime.Now;
	public DateTime UpdatedAt { get; set; } = DateTime.Now;

	// References
	public string? Category { get; set; } = null;
	public LightUser? Seller { get; set; } = null;
}