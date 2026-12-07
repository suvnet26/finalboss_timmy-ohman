using Hamstra.Core.Models;
using Hamstra.Core.Results;

public interface IUserService
{

	public User[] GetAll();
	User? GetById(int id);
	User? GetByUsername(string username);
	User? GetByEmail(string email);

	public Response<User?> RegisterUser(RegisterUserRequest request);

	public bool UsernameAvailable(string username);
	public bool EmailAvailable(string email);
}