using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Core.Contracts;

public interface IUserRepository
{
	public User[] GetAll();
	public User? GetById(int id);
	public User? GetByUsername(string username);
	public User? GetByEmail(string email);

	/// <summary>
	/// Adds a user to the repository and returns their ID.
	/// </summary>
	/// <returns>The ID of the newly added user. Defaults to <c>-1</c> on fail. </returns>
	public Response<int> AddUser(User user);

	public Response ChangePassword(int id, string newPasswordHash);


	// TODO: Add more business layer endpoints here later
	// Like: RegisterNew, Remove, etc..
}