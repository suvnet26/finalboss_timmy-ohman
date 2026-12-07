using Hamstra.Core.Contracts;

namespace Hamstra.Core.Models;

public class Auction : IAuditable
{
	public int Id { get; set; }
	public int SellerId { get; set; }
	public int StatusId { get; set; } = 0;
	public int CategoryId { get; set; }

	public string Name { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public decimal StartBid { get; set; }
	public decimal? BuyoutPrice { get; set; } = null;

	public DateTime StartDate { get; set; }
	public DateTime EndDate { get; set; }

	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;


	// Hydrated
	public AuctionStatus Status => (AuctionStatus)StatusId;

	// References
	public string? Category { get; set; } = null;
	public LightUser? Seller { get; set; } = null;
	public List<BidEntry> Bids { get; set; } = [];

	// API

	public bool HasBids => Bids.Count > 0;

	// Can be used to display a special leader box next to the actual bids or whatnor.
	public BidEntry? HighestBid
		=> HasBids ? Bids.FirstOrDefault(b => b.Amount == Bids.Max(bAgg => bAgg.Amount)) : null;

}