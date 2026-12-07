using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Core.Contracts;

public interface IUserService
{

	public User[] GetAll(bool includeRemoved = false);
	public User? GetById(int id, bool includeRemoved = false);
	public User? GetByUsername(string username, bool includeRemoved = false);
	public User? GetByEmail(string email, bool includeRemoved = false);

	public Response<User?> RegisterUser(RegisterUserRequest request);
	public Response<User?> Login(string usernameOrEmail, string password);
	/// <returns>The new hash</returns>
	public Response<string?> ChangePassword(User user, string currentPassword, string newPassword);

	public bool UsernameAvailable(string username);
	public bool EmailAvailable(string email);
}