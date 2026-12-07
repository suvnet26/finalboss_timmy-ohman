using Hamstra.Core.Models;
using Hamstra.Core.Results;

public interface IUserService
{

	public Response<User?> RegisterUser(RegisterUserRequest request);

	public bool UsernameAvailable(string username);
	public bool EmailAvailable(string email);
}