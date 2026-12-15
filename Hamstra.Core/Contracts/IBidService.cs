using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Core.Contracts;

public interface IBidService
{
	Bid[] GetAllByAuction(int id);

	public Response<Bid?> AddBid(AddBidRequest bid);
}