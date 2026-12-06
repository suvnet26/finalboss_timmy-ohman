using Dapper;
using Hamstra.Core.Contracts;
using Hamstra.Core.Models;

namespace Hamstra.Core.Data;

public class SqlUserRepository(SqlDBConnector _database) : IUserRepository
{
	public User[] GetAll()
	{
		using var db = _database.CreateConnection();
		return [.. db.Query<User>("SELECT * FROM User;")];
	}

	public User? GetById(int id)
	{
		throw new NotImplementedException();
	}
}