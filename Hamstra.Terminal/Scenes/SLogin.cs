using Hamstra.Core.Contracts;
using Hamstra.Core.Results;
using Hamstra.Terminal.Shared;
using RiverScenes;

namespace Hamstra.Terminal.Scenes;

class SLogin(IUserService _users) : IScene
{
	public void Enter()
	{
	}

	public void Exit()
	{
	}

	public SceneTransition Run()
	{
		while (true)
		{
			Console.Clear();
			Console.WriteLine("=====~* LOGIN *~=====");
			Console.WriteLine("Type /a at any prompt to abort.\n");

			Console.Write("Username or Email: ");
			string identifier = Console.ReadLine()?.Trim() ?? string.Empty;
			if (identifier == "/a")
				return new SceneTransition.Pop();

			Console.Write("Password: ");
			string password = ReadMaskedPassword();
			if (password == "/a")
				return new SceneTransition.Pop();

			var response = _users.Login(identifier, password);

			if (response.Status == ResponseStatus.Success && response.Payload is { } user)
			{
				GlobalState.CurrentUser = user;
				Console.Clear();
				Console.WriteLine("=====~* WELCOME *~=====\n");
				Console.WriteLine($"Logged in as: {user.FullName} (@{user.Username})");
				Console.WriteLine($"Email:         {user.Email}");
				Console.WriteLine($"Address:       {user.Address}");

				Console.WriteLine("\nPress any key to return to the main menu...");
				Console.ReadKey(intercept: true);

				return new SceneTransition.Pop();
			}

			Console.WriteLine($"\n{response.Message}");
			Console.WriteLine("Press any key to try again...");
			Console.ReadKey(intercept: true);
		}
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