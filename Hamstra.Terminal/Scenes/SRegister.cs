using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;
using RiverScenes;

namespace Hamstra.Terminal;

class SRegister(IUserRepository _users) : IScene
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

			if (string.IsNullOrWhiteSpace(username))
			{
				Console.WriteLine("Username cannot be empty.\n");
				continue;
			}

			if (_users.UsernameAvailable(username))
				break;

			Console.WriteLine($"Username \"{username}\" is already taken. Try another.\n");
		}

		string email;
		while (true)
		{
			email = Prompt("Email").ToLowerInvariant();
			if (email == "/a") return new SceneTransition.Pop();

			if (string.IsNullOrWhiteSpace(email))
			{
				Console.WriteLine("Email cannot be empty.\n");
				continue;
			}

			if (_users.EmailAvailable(email))
				break;

			Console.WriteLine($"Email \"{email}\" is already registered. Try another.\n");
		}

		string password;
		while (true)
		{
			password = Prompt("Password");
			if (password == "/a") return new SceneTransition.Pop();

			if (!string.IsNullOrWhiteSpace(password))
				break;

			Console.WriteLine("Password cannot be empty.\n");
		}

		string firstName = Prompt("First name");
		if (firstName == "/a") return new SceneTransition.Pop();

		string lastName = Prompt("Last name");
		if (lastName == "/a") return new SceneTransition.Pop();

		string address = Prompt("Address");
		if (address == "/a") return new SceneTransition.Pop();

		string ssn;
		while (true)
		{
			ssn = Prompt("SSN (YYYYMMDDXXXX)");
			if (ssn == "/a") return new SceneTransition.Pop();

			if (ssn.Length != 12 || !ssn.All(char.IsDigit))
			{
				Console.WriteLine("SSN must be exactly 12 digits (YYYYMMDDXXXX).\n");
				continue;
			}

			break;
		}

		DateTime now = DateTime.Now;

		var response = _users.RegisterUser(new User
		{
			Username = username,
			PasswordHash = password, // TODO: Hash in service layer
			FirstName = firstName,
			LastName = lastName,
			Address = address,
			Email = email,
			SSN = ssn,
			CreatedAt = now,
			UpdatedAt = now
		});

		Console.WriteLine();
		if (response.Status == ResponseStatus.Success)
			Console.WriteLine($"User \"{username}\" registered successfully!");
		else
			Console.WriteLine($"Failed to register user: {response.Message}");

		Console.WriteLine("\nPress any key to continue...");
		Console.ReadKey(intercept: true);

		return new SceneTransition.Pop();
	}

	static string Prompt(string label)
	{
		Console.Write($"{label}: ");
		return Console.ReadLine()?.Trim() ?? string.Empty;
	}
}