using Hamstra.Core.Contracts;
using Hamstra.Core.Results;
using Hamstra.Core.Validators;
using Hamstra.Terminal.Shared;
using RiverScenes;

namespace Hamstra.Terminal.Scenes;

class SSettings(IUserService _users) : IScene
{
	SceneTransition? _deferredTransition;
	Menu _menu = null!;

	public void Enter()
	{
		_deferredTransition = null;

		_menu = new([
			new(ConsoleKey.C, "Change password", ChangePassword),
			new(ConsoleKey.Escape, "Back", () => _deferredTransition = new SceneTransition.Pop()),
		]);
	}

	public void Exit()
	{
	}

	public SceneTransition Run()
	{
		while (true)
		{
			Console.Clear();
			Console.WriteLine("=====~* HAMSTRA *~=====");
			Console.WriteLine(GlobalState.BrowsingAs);
			Console.WriteLine("Settings\n");
			Console.WriteLine(_menu.MenuRows);

			var a = _menu.GetAction(Console.ReadKey(intercept: true).Key);
			if (a is null)
			{
				Console.WriteLine("Not a valid choice!");
				Pause();
			}
			else
			{
				a?.Action();
			}

			if (_deferredTransition is not null)
				return _deferredTransition;
		}
	}

	void ChangePassword()
	{
		if (GlobalState.CurrentUser is not { } currentUser)
			return;

		Console.Clear();
		Console.WriteLine("=====~* CHANGE PASSWORD *~=====");
		Console.WriteLine("Type /a at any prompt to abort.\n");

		Console.Write("Current password: ");
		string currentPassword = ReadMaskedPassword();
		if (currentPassword == "/a") return;

		string newPassword;
		while (true)
		{
			Console.Write("New password: ");
			newPassword = ReadMaskedPassword();
			if (newPassword == "/a") return;

			if (!UserValidator.PasswordIsValid(newPassword))
			{
				Console.WriteLine("Password must be at least 8 characters and cannot start or end with spaces.\n");
				continue;
			}

			Console.Write("Confirm new password: ");
			string confirmPassword = ReadMaskedPassword();
			if (confirmPassword == "/a") return;

			if (newPassword != confirmPassword)
			{
				Console.WriteLine("Passwords do not match.\n");
				continue;
			}

			break;
		}

		var response = _users.ChangePassword(currentUser, currentPassword, newPassword);

		Console.WriteLine();
		if (response.Status == ResponseStatus.Success && response.Payload is not null)
		{
			GlobalState.CurrentUser = _users.GetById(currentUser.Id);
			Console.WriteLine("Password updated successfully!");
		}
		else
		{
			Console.WriteLine($"Failed to update password: {response.Message}");
		}

		Pause();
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

	static void Pause()
	{
		Console.WriteLine("\nPress any key to continue...");
		Console.ReadKey(intercept: true);
	}
}