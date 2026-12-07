using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Core.Contracts;

public interface IUserRepository
{
	User[] GetAll();
	User? GetById(int id);
	User? GetByUsername(string username);
	User? GetByEmail(string email);

	/// <summary>
	/// Adds a user to the repository and returns their ID.
	/// </summary>
	/// <returns>The ID of the newly added user. Defaults to <c>-1</c> on fail. </returns>
	Response<int> RegisterUser(User user);

	bool UsernameAvailable(string username);
	bool EmailAvailable(string email);

	// TODO: Add more business layer endpoints here later
	// Like: RegisterNew, Remove, etc..
}