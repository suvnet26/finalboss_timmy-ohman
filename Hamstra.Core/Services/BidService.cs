using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Core.Services;

public class BidService(IBidRepository bidRepo) : IBidService
{
	readonly IBidRepository _bidRepo = bidRepo;

	public Response<Bid?> AddBid(AddBidRequest request)
	{
		// TODO: Validate
		// Amount > 0 and > minimumbid
		// Auction exist (need auction repo)
		// Auction status is active
		// Auction end date is not passed
		// Auction seller is not bid user
		// Highest bidder is not bid user - Why would we want to raise the price against ourselves?

		// TODO: Capture old highest bidder and send them a notification that they got outbidded.

		Bid bid = new()
		{
			AuctionId = request.AuctionId,
			UserId = request.Bidder.Id,
			Amount = request.Amount,
			CreatedAt = request.CreatedAt,
			Bidder = request.Bidder
		};

		var repoResponse = _bidRepo.AddBid(bid);
		if (repoResponse.Status != ResponseStatus.Success)
			return new(repoResponse.Status, null, repoResponse.Message);

		// Set the real DB-ID for the bid before we send it back.
		bid.Id = repoResponse.Payload;

		// TODO: Add buyout
		// If buyout price exist
		// and If bid is higher or equal to buyout
		// Close auction and make the bid user the winner.

		return new(ResponseStatus.Success, bid);
	}

	public Bid[] GetAllByAuction(int id)
		=> _bidRepo.GetAllByAuction(id);
}