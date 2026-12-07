using Dapper;
using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;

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

	public User? GetByEmail(string email)
	{
		throw new NotImplementedException();
	}

	public User? GetByUsername(string username)
	{
		throw new NotImplementedException();
	}

	public Response RegisterUser(User user)
	{
		throw new NotImplementedException();
	}

	public bool UsernameAvailable(string username)
	{
		throw new NotImplementedException();
	}

	public bool EmailAvailable(string email)
	{
		throw new NotImplementedException();
	}
}