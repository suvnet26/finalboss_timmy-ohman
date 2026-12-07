using Dapper;
using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Core.Data;

// TODO: MAKE THIS INTERNAL ONCE WE HAVE A SERVICE!!!!!
public class SqlUserRepository(SqlDBConnector _database) : IUserRepository
{

	public User[] GetAll()
	{
		using var db = _database.CreateConnection();
		return [.. db.Query<User>("SELECT * FROM User;")];
	}

	public User? GetById(int id)
	{
		using var db = _database.CreateConnection();
		return db.QuerySingleOrDefault<User>("SELECT * FROM User WHERE Id = '@id';", new { id });
	}

	public User? GetByEmail(string email)
	{
		using var db = _database.CreateConnection();
		return db.QuerySingleOrDefault<User>("SELECT * FROM User WHERE Email = '@email';", new { email });
	}

	public User? GetByUsername(string username)
	{
		using var db = _database.CreateConnection();
		return db.QuerySingleOrDefault<User>("SELECT * FROM User WHERE Username = '@username';", new { username });
	}

	public Response RegisterUser(User user)
	{
		throw new NotImplementedException();
	}

	public bool UsernameAvailable(string username)
		=> GetByUsername(username) is null;

	public bool EmailAvailable(string email)
		=> GetByEmail(email) is null;
}