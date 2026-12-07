namespace Hamstra.Core.Models;

// Note to self: 
// Draft and cancelled will probably never be used in this project, sadly. 
// However, it's better to keep them in case we make a mad dash.

public enum AuctionStatus
{
	None = 0,
	Draft = 1,
	Active = 2,
	Ended = 3,
	Sold = 4,
	Cancelled = 5
}