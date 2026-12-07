using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Core.Services;

public class AuctionService(IAuctionRepository auctionRepo) : IAuctionService
{
	readonly IAuctionRepository _auctionRepo = auctionRepo;

	public Response<Auction?> CreateAuction(CreateAuctionRequest request)
	{
		throw new NotImplementedException();
	}

	public Response EndAuction(int id)
	{
		throw new NotImplementedException();
	}

	public LightAuction[] GetAll(bool includeInactive = false)
		=> [.. _auctionRepo.GetAll().Where(a => IsVisible(a, includeInactive))];

	public Auction? GetById(int id)
		=> _auctionRepo.GetById(id);

	// HELPERS

	static bool IsVisible(LightAuction? auction, bool includeInactive)
		=> auction is not null &&
			auction.Status != AuctionStatus.None &&
			auction.Status != AuctionStatus.Draft &&
			(includeInactive || auction.Status == AuctionStatus.Active);

	// Might not need this override since each time we call for a specidfic auction
	// The implication is already that we're interersted no matter if it's inactive.
	// static bool IsVisible(Auction? auction, bool includeInactive)
	// 	=> auction is not null &&
	// 		auction.Status != AuctionStatus.None &&
	// 		auction.Status != AuctionStatus.Draft &&
	// 		(includeInactive || auction.Status == AuctionStatus.Active);
}