using Hamstra.Core.Models;

namespace Hamstra.Core.Validators;

public static class BidValidator
{
	public static bool BidRequestIsValid(AddBidRequest request)
	{
		if (request.Amount <= 0 || request.AuctionId < 1 || request.Bidder is null || request.CreatedAt > DateTime.UtcNow)
			return false;

		return true;
	}
}