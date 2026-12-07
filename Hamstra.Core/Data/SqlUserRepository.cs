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
		return db.QuerySingleOrDefault<User>("SELECT * FROM User WHERE Id = @id;", new { id });
	}

	public User? GetByEmail(string email)
	{
		using var db = _database.CreateConnection();
		return db.QuerySingleOrDefault<User>("SELECT * FROM User WHERE Email = @email;", new { email });
	}

	public User? GetByUsername(string username)
	{
		using var db = _database.CreateConnection();
		return db.QuerySingleOrDefault<User>("SELECT * FROM User WHERE Username = @username;", new { username });
	}

	public Response<int> RegisterUser(User user)
	{
		using var db = _database.CreateConnection();

		// Note, we could use the NOW() method, but it's better to just let the service layer manage the time. 
		// That way we have less places to look for bugs in the future.

		try
		{

			int id = db.ExecuteScalar<int>(
			""" 
			INSERT INTO User (Username, PasswordHash, FirstName, LastName, Address, Email, SSN, CreatedAt, UpdatedAt, RemovedAt)
			VALUES (@Username, @PasswordHash, @FirstName, @LastName, @Address, @Email, @SSN, @CreatedAt, @UpdatedAt, @RemovedAt)
			RETURNING Id;
			""", user);

			return new(ResponseStatus.Success, id);
		}
		catch (MySqlException e) when (e.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
		{
			if (e.Message.Contains("UQ_User_Username", StringComparison.OrdinalIgnoreCase))
				return new(ResponseStatus.Failed, -1, "Username already exists.");

			if (e.Message.Contains("UQ_User_Email", StringComparison.OrdinalIgnoreCase))
				return new(ResponseStatus.Failed, -1, "Email already exists.");

			if (e.Message.Contains("UQ_User_SSN", StringComparison.OrdinalIgnoreCase))
				return new(ResponseStatus.Failed, -1, "SSN already exists.");

			return new(ResponseStatus.Failed, -1, "Unknown collision with existing database entry.");
		}
		catch (Exception e)
		{
			return new(ResponseStatus.Error, -1, e.Message);
		}
	}

	// TODO: Move these into the service layer later!
	public bool UsernameAvailable(string username)
		=> GetByUsername(username) is null;

	public bool EmailAvailable(string email)
		=> GetByEmail(email) is null;
}