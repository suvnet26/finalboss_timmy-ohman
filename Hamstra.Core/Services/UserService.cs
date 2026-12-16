using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;
using Hamstra.Core.Validators;
using Crypt = BCrypt.Net.BCrypt;

namespace Hamstra.Core.Services;

public class UserService(IUserRepository userRepo) : IUserService
{
	readonly IUserRepository _userRepo = userRepo;

	public bool UsernameAvailable(string username)
		=> _userRepo.GetByUsername(username) is null;

	public bool EmailAvailable(string email)
		=> _userRepo.GetByEmail(email) is null;

	public Response<User?> RegisterUser(RegisterUserRequest request)
	{
		// TODO: Move this to UI / middle layer
		if (!UserValidator.UserNameIsValid(request.Username) || !UserValidator.EmailIsValid(request.Email) || !UserValidator.PasswordIsValid(request.Password) || !UserValidator.NameIsValid(request.FirstName) || UserValidator.NameIsValid(request.LastName))
			return new(ResponseStatus.Failed, null, "Not a valid user request.");

		if (_userRepo.GetByUsername(request.Username) is not null)
			return new(ResponseStatus.Failed, null, "Username already exists.");

		if (_userRepo.GetByEmail(request.Email) is not null)
			return new(ResponseStatus.Failed, null, "Email is already registered.");

		// NOTE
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

	public Response<User?> Login(string usernameOrEmail, string password)
	{
		usernameOrEmail = usernameOrEmail.Trim();
		password = password.Trim();

		if (string.IsNullOrWhiteSpace(usernameOrEmail) || string.IsNullOrWhiteSpace(password))
			return new(ResponseStatus.Failed, null, "You must enter both your username and password.");

		var user = usernameOrEmail.Contains('@') ?
		_userRepo.GetByEmail(usernameOrEmail) :
		_userRepo.GetByUsername(usernameOrEmail);

		const string USERNAME_OR_PASSWORD_MSG = "Wrong username or password.";

		if (user is null)
			return new(ResponseStatus.Failed, null, USERNAME_OR_PASSWORD_MSG);

		// If this happens, we have managed to identify a removed account.
		// Idk how this would work with GDPR, so I am keeping it as a separate check in case we want to sanitize the user. 
		// This could also be a grace-period where the user can login to re-activate the account?
		if (user.IsRemoved())
			return new(ResponseStatus.Failed, null, USERNAME_OR_PASSWORD_MSG);

		if (!Crypt.Verify(password, user.PasswordHash))
			return new(ResponseStatus.Failed, null, USERNAME_OR_PASSWORD_MSG);

		return new(ResponseStatus.Success, user);
	}

	public User[] GetAll(bool includeRemoved = false)
		=> [.. _userRepo.GetAll().Where(u => IsVisible(u, includeRemoved))];

	public User? GetById(int id, bool includeRemoved = false)
	{
		var user = _userRepo.GetById(id);
		return IsVisible(user, includeRemoved) ? user : null;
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

	public Response<string?> ChangePassword(User user, string currentPassword, string newPassword)
	{

		if (!Crypt.Verify(currentPassword, user.PasswordHash))
			return new(ResponseStatus.Failed, null, "Authentication failed.");

		if (string.IsNullOrWhiteSpace(newPassword))
			return new(ResponseStatus.Failed, null, "Password cannot be empty.");

		// TODO: Add password verification here later using the same verifier as in the other method
		// (Once it's created)

		string hash = Crypt.HashPassword(newPassword);

		var response = _userRepo.ChangePassword(user.Id, hash);

		if (response.Status == ResponseStatus.Success)
			return new(ResponseStatus.Success, hash, null);

		return new(ResponseStatus.Error, null, response.Message);
	}

	// TOOD: Add remove user, login, etc
	// Login might not fit here since that is technically an Auth thing, but this project can't continue to grow...
}