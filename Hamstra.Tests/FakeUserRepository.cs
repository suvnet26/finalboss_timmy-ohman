using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Tests;

class FakeUserRepository : IUserRepository
{
	List<User> _users = [];

	public Response<int> AddUser(User user)
	{
		// This will always be true if we reuse objects.
		// Could be fixed with a dictionary or something, but this is enough for basic testing.
		if (!_users.Contains(user))
		{
			_users.Add(user);
			return new(ResponseStatus.Success, _users.Count - 1, null);
		}

		return new(ResponseStatus.Failed, -1, null);
	}

	public Response ChangePassword(int id, string newPasswordHash)
	{
		try
		{
			_users[id].PasswordHash = newPasswordHash;
			return new(ResponseStatus.Success, null);
		}
		catch
		{
			return new(ResponseStatus.Failed, null);
		}
	}

	public User[] GetAll()
	{
		return [.. _users];
	}

	public User? GetByEmail(string email)
	{
		return _users.FirstOrDefault(u => (u.Email ?? string.Empty).Equals(email, StringComparison.InvariantCultureIgnoreCase));
	}

	public User? GetById(int id)
	{
		return _users[id];
	}

	public User? GetByUsername(string username)
	{
		return _users.FirstOrDefault(u => (u.Username ?? string.Empty).Equals(username, StringComparison.InvariantCultureIgnoreCase));
	}
}