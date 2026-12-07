namespace Hamstra.Core.Services;

using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;

public class UserService(IUserRepository userRepo) : IUserService
{
	readonly IUserRepository _userRepo = userRepo;

	public bool UsernameAvailable(string username)
		=> _userRepo.GetByUsername(username) is null;

	public bool EmailAvailable(string email)
		=> _userRepo.GetByEmail(email) is null;

	public Response<User?> RegisterUser(RegisterUserRequest request)
	{
		throw new NotImplementedException();
	}
}