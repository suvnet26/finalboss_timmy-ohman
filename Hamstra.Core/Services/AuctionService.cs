using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Core.Services;

public class AuctionService(IAuctionRepository auctionRepo) : IAuctionService
{
	readonly IAuctionRepository _auctionRepo = auctionRepo;

	public Auction? GetById(int id)
	{
		throw new NotImplementedException();
	}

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


	// HELPERS

	static bool IsVisible(LightAuction? auction, bool includeInactive)
		=> auction is not null &&
			auction.Status != AuctionStatus.None &&
			auction.Status != AuctionStatus.Draft &&
			(includeInactive || auction.Status == AuctionStatus.Active);

	static bool IsVisible(Auction? auction, bool includeInactive)
		=> auction is not null &&
			auction.Status != AuctionStatus.None &&
			auction.Status != AuctionStatus.Draft &&
			(includeInactive || auction.Status == AuctionStatus.Active);
}