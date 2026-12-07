namespace Hamstra.Core.Models;

// Note to self: 
// Draft and cancelled will probably never be used in this project, sadly. 
// However, it's better to keep them in case we make a mad dash.

public enum AuctionStatus
{
	None = 0,
	// Created but not posted / started
	Draft = 1,
	// Taking bids.
	Active = 2,
	// Ended with no buyer, or buyer has not yet paid.
	Ended = 3,
	// Ended and the buyer has paid.
	Sold = 4,
	// Seller aborted the auction.
	Cancelled = 5
}