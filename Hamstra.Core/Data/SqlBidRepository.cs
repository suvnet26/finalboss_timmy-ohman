using Dapper;
using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Core.Data;

// It's dumb and unsafe to leave a backdoor system open like this. 
// A tired or inexperienced porogrammer could easily use this by accident.
// The propper way would probably be to use some kind of factory class that holds
// all dependencies or something. I won't even speculate because it's out of scope.
// I know this is bad.

/// <remarks>
/// This class is not for external consumption! Use <c>AuctionService</c> instead!
/// </remarks>
public class SqlBidRepository(SqlDBConnector _database) : IBidRepository
{
	public Bid[] GetAllByAuction(int id)
	{
		using var db = _database.CreateConnection();
		return [.. db.Query<Bid>("SELECT * FROM Bid b WHERE b.AuctionId = @id", new { id })];
	}

	public Response<int> AddBid(Bid bid)
	{
		throw new NotImplementedException();
	}


}