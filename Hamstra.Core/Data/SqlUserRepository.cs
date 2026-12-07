using Dapper;
using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;
using MySqlConnector;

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
		using var db = _database.CreateConnection();

		// Note, we could use the NOW() method, but it's better to just let the service layer manage the time. 
		// That way we have less places to look for bugs in the future.

		try
		{

			db.Execute($""" 
			INSERT INTO User (Username, PasswordHash, FirstName, LastName, Address, Email, SSN, CreatedAt, UpdatedAt, RemovedAt)
			VALUES (@Username, @PasswordHash, @FirstName, @LastName, @Address, @Email, @SSN, @CreatedAt, @UpdatedAt, @RemovedAt)
			""", user);

			return new(ResponseStatus.Success);
		}
		catch (MySqlException e) when (e.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
		{
			if (e.Message.Contains("UQ_User_Username", StringComparison.OrdinalIgnoreCase))
				return new(ResponseStatus.Failed, "Username already exists.");

			if (e.Message.Contains("UQ_User_Email", StringComparison.OrdinalIgnoreCase))
				return new(ResponseStatus.Failed, "Email already exists.");

			if (e.Message.Contains("UQ_User_SSN", StringComparison.OrdinalIgnoreCase))
				return new(ResponseStatus.Failed, "SSN already exists.");

			return new(ResponseStatus.Failed, "Unknown collision with existing database entry.");
		}
		catch (Exception e)
		{
			return new(ResponseStatus.Error, e.Message);
		}
	}

	public bool UsernameAvailable(string username)
		=> GetByUsername(username) is null;

	public bool EmailAvailable(string email)
		=> GetByEmail(email) is null;
}