using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Core.Contracts;

public interface IUserService
{

	public User[] GetAll(bool includeRemoved = false);
	User? GetById(int id, bool includeRemoved = false);
	User? GetByUsername(string username, bool includeRemoved = false);
	User? GetByEmail(string email, bool includeRemoved = false);

	public Response<User?> RegisterUser(RegisterUserRequest request);
	public Response<User?> Login(string usernameOrEmail, string password);

	public bool UsernameAvailable(string username);
	public bool EmailAvailable(string email);
}