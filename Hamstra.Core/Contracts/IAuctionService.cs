using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Core.Contracts;

// TODO: Create a small service that just polls the database each minute and kills auctions.
// If it isn't too hard to attach to the server using observer pattern, do that instead.

public interface IAuctionService
{
	LightAuction[] GetAll(bool includeInactive = false);
	Auction? GetById(int id);

	public Response<Auction?> CreateAuction(CreateAuctionRequest request);
	public Response EndAuction(int id);
}