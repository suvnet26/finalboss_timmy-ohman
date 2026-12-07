using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Core.Contracts;

// TODO: Create a small service that just polls the database each minute and kills auctions.
// If it isn't too hard to attach to the server using observer pattern, do that instead.

public interface IAuctionService
{
	public LightAuction[] GetAll(bool includeInactive = false);
	public Auction? GetById(int id);

	public LightAuction[] GetAuctionsByBidder(int userId);
	public LightAuction[] GetAuctionsBySeller(int userId);

	public Response<Auction?> CreateAuction(CreateAuctionRequest request);
	public Response EndAuction(int id);
}