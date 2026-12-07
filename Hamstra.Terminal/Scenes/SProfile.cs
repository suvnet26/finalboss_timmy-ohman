using Hamstra.Core.Contracts;
using Hamstra.Core.Results;
using Hamstra.Terminal.Shared;
using RiverScenes;

namespace Hamstra.Terminal.Scenes;

class SProfile(IUserService _users) : IScene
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
			Console.WriteLine("User Profile\n");

			if (GlobalState.CurrentUser is not { } u)
			{
				Console.WriteLine("No user currently logged in.");
				Console.WriteLine("\nPress any key to return...");
				Console.ReadKey(intercept: true);
				return new SceneTransition.Pop();
			}

			Console.WriteLine($"Username:   {u.Username}");
			Console.WriteLine($"Full Name:  {u.FullName}");
			Console.WriteLine($"Email:      {u.Email}");
			Console.WriteLine($"Address:    {u.Address}");
			Console.WriteLine($"SSN:        {u.SSN}");
			Console.WriteLine($"Created:    {u.CreatedAt:yyyy-MM-dd HH:mm}");
			Console.WriteLine($"Updated:    {u.UpdatedAt:yyyy-MM-dd HH:mm}");

			Console.WriteLine("\n-----------------------");
			Console.WriteLine(_menu.MenuRows);

			var a = _menu.GetAction(Console.ReadKey(intercept: true).Key);
			if (a is null)
			{
				Console.WriteLine("Not a valid choice!");
				Console.WriteLine("Press any key to continue...");
				Console.ReadKey(intercept: true);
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

		Console.Write("New password: ");
		string newPassword = ReadMaskedPassword();
		if (newPassword == "/a") return;

		if (string.IsNullOrWhiteSpace(newPassword))
		{
			Console.WriteLine("\nNew password cannot be empty.");
			Pause();
			return;
		}

		Console.Write("Confirm new password: ");
		string confirmPassword = ReadMaskedPassword();
		if (confirmPassword == "/a") return;

		if (newPassword != confirmPassword)
		{
			Console.WriteLine("\nPasswords do not match.");
			Pause();
			return;
		}

		var response = _users.ChangePassword(currentUser, currentPassword, newPassword);

		Console.WriteLine();
		if (response.Status == ResponseStatus.Success && response.Payload is { } newHash)
		{
			// Hacky, but whatever. We just re-hydrate the entire user.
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