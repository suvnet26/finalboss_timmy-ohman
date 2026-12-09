using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Core.Services;

public class BidService(IBidRepository bidRepo) : IBidService
{
	readonly IBidRepository _bidRepo = bidRepo;

	public Response<Bid?> AddBid(Bid bid)
	{
		throw new NotImplementedException();
	}

	public Bid[] GetAllByAuction(int id)
		=> _bidRepo.GetAllByAuction(id);
}