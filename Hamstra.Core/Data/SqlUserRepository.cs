using Dapper;
using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;
using MySqlConnector;

namespace Hamstra.Core.Data;

// It's dumb and unsafe to leave a backdoor system open like this. 
// A tired or inexperienced porogrammer could easily use this by accident.
// The propper way would probably be to use some kind of factory class that holds
// all dependencies or something. I won't even speculate because it's out of scope.
// I know this is bad.

/// <remarks>
/// This class is not for external consumption! Use <c>USerService</c> instead!
/// </remarks>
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

	public Response<int> AddUser(User user)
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

	public Response ChangePassword(int id, string newPasswordHash)
	{
		using var db = _database.CreateConnection();

		try
		{
			int rows = db.Execute("""
			UPDATE User
			SET PasswordHash = @newPasswordHash, UpdatedAt = @updatedAt
			WHERE Id = @id;
			""", new { id, newPasswordHash, updatedAt = DateTime.UtcNow });

			if (rows > 0)
				return new(ResponseStatus.Success);

			return new(ResponseStatus.Failed, "Failed to update the database.");
		}
		catch (Exception e)
		{
			return new(ResponseStatus.Error, e.Message);
		}
	}
}