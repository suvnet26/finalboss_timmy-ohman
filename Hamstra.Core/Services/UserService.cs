namespace Hamstra.Core.Services;

using Hamstra.Core.Contracts;

public class UserService(IUserRepository userRepo) : IUserService
{
	readonly IUserRepository _userRepo = userRepo;

	public bool UsernameAvailable(string username)
		=> _userRepo.GetByUsername(username) is null;

	public bool EmailAvailable(string email)
		=> _userRepo.GetByEmail(email) is null;

}