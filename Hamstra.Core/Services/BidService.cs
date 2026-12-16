using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;
using Hamstra.Core.Validators;

namespace Hamstra.Core.Services;

public class BidService(IBidRepository bidRepo, IAuctionRepository auctionRepo) : IBidService
{
	readonly IBidRepository _bidRepo = bidRepo;
	readonly IAuctionRepository _auctionRepo = auctionRepo;

	public Response<Bid?> AddBid(AddBidRequest request)
	{
		// TODO: Move this to UI / middle layer
		if (!BidValidator.BidRequestIsValid(request))
			return new(ResponseStatus.Failed, null, "Bid request is invalid.");

		var auction = _auctionRepo.GetById(request.AuctionId);

		if (auction is null)
			return new(ResponseStatus.Failed, null, "The auction for this bid request does not exist.");

		if (auction.Status != AuctionStatus.Active)
			return new(ResponseStatus.Failed, null, "The selected auction does not accept bids.");

		if (auction.Seller?.Id == request.Bidder.Id)
			return new(ResponseStatus.Failed, null, "A user may not bid on their own auction.");

		if (auction.HighestBid?.Bidder?.Id == request.Bidder.Id)
			return new(ResponseStatus.Failed, null, "Users may not outbid themselves.");

		if (request.Amount < auction.StartBid)
			return new(ResponseStatus.Failed, null, "The bid must be higher than or equals the start bid.");

		if (request.Amount <= auction.HighestBid?.Amount)
			return new(ResponseStatus.Failed, null, "The bid must be higher than the current highest bid.");

		// TODO: Capture old highest bidder and send them a notification that they got outbidded.

		Bid bid = new()
		{
			AuctionId = request.AuctionId,
			UserId = request.Bidder.Id,
			Amount = request.Amount,
			CreatedAt = request.CreatedAt,
			Bidder = request.Bidder
		};

		// If we have a buyout, we kill the auction when placing the bid (if we hit the buyout limit)
		if (auction.BuyoutPrice is not null && request.Amount >= auction.BuyoutPrice)
		{
			bid.Amount = (decimal)auction.BuyoutPrice;
			_auctionRepo.EndAuction(auction.Id, isSold: true);
		}

		var repoResponse = _bidRepo.AddBid(bid);
		if (repoResponse.Status != ResponseStatus.Success)
			return new(repoResponse.Status, null, repoResponse.Message);

		// Set the real DB-ID for the bid before we send it back.
		bid.Id = repoResponse.Payload;

		return new(ResponseStatus.Success, bid, $"Bid placed with amount {bid.Amount} SEK.");
	}

	public Bid[] GetAllByAuction(int id)
		=> _bidRepo.GetAllByAuction(id);
}