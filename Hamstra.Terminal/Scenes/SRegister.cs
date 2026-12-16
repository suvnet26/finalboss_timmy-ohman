using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;
using Hamstra.Core.Validators;
using RiverScenes;

namespace Hamstra.Terminal.Scenes;

class SRegister(IUserService _users) : IScene
{
	public void Enter()
	{
	}

	public void Exit()
	{
	}

	public SceneTransition Run()
	{
		Console.Clear();
		Console.WriteLine("=====~* REGISTER *~=====");
		Console.WriteLine("Type /a at any prompt to abort.\n");

		string username;
		while (true)
		{
			username = Prompt("Username");
			if (username == "/a") return new SceneTransition.Pop();

			if (!UserValidator.UserNameIsValid(username))
			{
				Console.WriteLine("Username must be at least 4 characters and contain no invalid filename characters.\n");
				continue;
			}

			if (!_users.UsernameAvailable(username))
			{
				Console.WriteLine("Username is already taken.\n");
				continue;
			}

			break;
		}

		string email;
		while (true)
		{
			email = Prompt("Email");
			if (email == "/a") return new SceneTransition.Pop();

			if (!UserValidator.EmailIsValid(email))
			{
				Console.WriteLine("Invalid email format (expected user@domain.tld).\n");
				continue;
			}

			if (!_users.EmailAvailable(email))
			{
				Console.WriteLine("Email is already registered.\n");
				continue;
			}

			break;
		}

		string password;
		while (true)
		{
			Console.Write("Password: ");
			password = ReadMaskedPassword();
			if (password == "/a") return new SceneTransition.Pop();

			if (!UserValidator.PasswordIsValid(password))
			{
				Console.WriteLine("Password must be at least 8 characters and cannot start or end with spaces.\n");
				continue;
			}

			Console.Write("Confirm Password: ");
			string confirm = ReadMaskedPassword();
			if (confirm == "/a") return new SceneTransition.Pop();

			if (password != confirm)
			{
				Console.WriteLine("Passwords do not match.\n");
				continue;
			}

			break;
		}

		string firstName;
		while (true)
		{
			firstName = PromptRaw("First Name");
			if (firstName.Trim() == "/a") return new SceneTransition.Pop();

			if (!UserValidator.NameIsValid(firstName))
			{
				Console.WriteLine("First name cannot be empty or start/end with spaces.\n");
				continue;
			}

			break;
		}

		string lastName;
		while (true)
		{
			lastName = PromptRaw("Last Name");
			if (lastName.Trim() == "/a") return new SceneTransition.Pop();

			if (!UserValidator.NameIsValid(lastName))
			{
				Console.WriteLine("Last name cannot be empty or start/end with spaces.\n");
				continue;
			}

			break;
		}

		string address;
		while (true)
		{
			address = Prompt("Address");
			if (address == "/a") return new SceneTransition.Pop();
			if (!string.IsNullOrWhiteSpace(address)) break;
			Console.WriteLine("Address cannot be empty.\n");
		}

		string ssn;
		while (true)
		{
			ssn = Prompt("SSN (12 digits, YYYYMMDDXXXX)");
			if (ssn == "/a") return new SceneTransition.Pop();

			if (ssn.Length == 12 && ssn.All(char.IsDigit))
				break;

			Console.WriteLine("SSN must be exactly 12 digits.\n");
		}

		var request = new RegisterUserRequest(
			Username: username,
			Password: password,
			FirstName: firstName,
			LastName: lastName,
			Address: address,
			Email: email,
			SSN: ssn
		);

		var response = _users.RegisterUser(request);

		Console.WriteLine();
		if (response.Status == ResponseStatus.Success && response.Payload is { } createdUser)
			Console.WriteLine($"Account created! Welcome, @{createdUser.Username}!");
		else
			Console.WriteLine($"Registration failed: {response.Message}");

		Console.WriteLine("\nPress any key to continue...");
		Console.ReadKey(intercept: true);

		return new SceneTransition.Pop();
	}

	static string Prompt(string label)
	{
		Console.Write($"{label}: ");
		return Console.ReadLine()?.Trim() ?? string.Empty;
	}

	static string PromptRaw(string label)
	{
		Console.Write($"{label}: ");
		return Console.ReadLine() ?? string.Empty;
	}

	static string ReadMaskedPassword()
	{
		string password = string.Empty;

		while (true)
		{
			var keyInfo = Console.ReadKey(intercept: true);

			if (keyInfo.Key == ConsoleKey.Enter)
			{
				Console.WriteLine();
				return password;
			}

			if (keyInfo.Key == ConsoleKey.Backspace)
			{
				if (password.Length > 0)
				{
					password = password[..^1];
					Console.Write("\b \b");
				}
				continue;
			}

			if (!char.IsControl(keyInfo.KeyChar))
			{
				password += keyInfo.KeyChar;
				Console.Write('*');
			}
		}
	}
}