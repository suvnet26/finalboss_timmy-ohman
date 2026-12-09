using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Core.Contracts;

public interface IBidRepository
{
	Bid[] GetAllByAuction(int id);

	public Response<int> AddBid(Bid bid);
}