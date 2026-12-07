using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;
using Crypt = BCrypt.Net.BCrypt;

namespace Hamstra.Core.Services;

public class UserService(IUserRepository userRepo, string pepper) : IUserService
{
	readonly IUserRepository _userRepo = userRepo;
	readonly string _pepper = pepper;

	public bool UsernameAvailable(string username)
		=> _userRepo.GetByUsername(username) is null;

	public bool EmailAvailable(string email)
		=> _userRepo.GetByEmail(email) is null;

	public Response<User?> RegisterUser(RegisterUserRequest request)
	{
		// TODO: Validate all fields
		// Is username free? Is it long enough? 
		// Is password safe enough? 
		// Should probably do that through a Validator Object.
		// We will have to DI the crap out of this class...
		// Super interesting idea that I found: Make a generic validator that takes in a thing, then validates that thing.
		// That way each validation class is literally just 1 validation and we send a collection of them as an argument to the class.
		// Might be bloaty, but I want to try it when it's time for that.

		// Skipping pepper for scope control, but I know it would be good to pre-bake with something like SHA256.
		string hash = Crypt.HashPassword(request.Password);

		// https://stackoverflow.com/a/62160
		var now = DateTime.UtcNow;

		var user = new User
		{
			Username = request.Username.Trim(),
			PasswordHash = hash,
			FirstName = request.FirstName.Trim(),
			LastName = request.LastName.Trim(),
			Address = request.Address.Trim(),
			Email = request.Email.Trim(),
			SSN = request.SSN.Trim(),
			CreatedAt = now,
			UpdatedAt = now,
			RemovedAt = null
		};

		var response = _userRepo.AddUser(user);

		if (response.Status == ResponseStatus.Success)
		{
			user.Id = response.Payload;
			return new(response.Status, user);
		}

		return new(response.Status, null, response.Message);
	}

	public User[] GetAll(bool includeRemoved = false)
		=> [.. _userRepo.GetAll().Where(u => IsVisible(u, includeRemoved))];

	public User? GetById(int id, bool includeRemoved = false)
	{
		var user = _userRepo.GetById(id);
		return IsVisible(_userRepo.GetById(id), includeRemoved) ? user : null;
	}

	public User? GetByUsername(string username, bool includeRemoved = false)
	{
		var user = _userRepo.GetByUsername(username);
		return IsVisible(user, includeRemoved) ? user : null;
	}

	public User? GetByEmail(string email, bool includeRemoved = false)
	{
		var user = _userRepo.GetByEmail(email);
		return IsVisible(user, includeRemoved) ? user : null;
	}

	static bool IsVisible(User? user, bool includeRemoved)
		=> user is not null && (includeRemoved || !user.IsRemoved());

	// TOOD: Add remove user, login, etc
	// Login might not fit here since that is technically an Auth thing, but this project can't continue to grow...
}