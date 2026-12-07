using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Terminal.Shared;
using RiverScenes;

namespace Hamstra.Terminal.Scenes;

class SUsers : IScene
{
	readonly IUserService _users;
	readonly Menu _menu;
	SceneTransition? _deferredTransition;

	public SUsers(IUserService users)
	{
		_users = users;
		_menu = new([
			new(ConsoleKey.L, "List all users", ListAllUsers),
			new(ConsoleKey.S, "Search users", SearchUsers),
			new(ConsoleKey.Escape, "Back", () => _deferredTransition = new SceneTransition.Pop()),
		]);
	}

	public void Enter()
	{
		_deferredTransition = null;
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
			Console.WriteLine();
			Console.WriteLine("Manage users");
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

	void ListAllUsers()
	{
		Console.Clear();
		Console.WriteLine("=====~* ALL USERS *~=====\n");

		var activeUsers = _users
			.GetAll()
			.Where(u => !u.IsRemoved())
			.ToArray();

		PrintUsers(activeUsers);
		Pause();
	}

	void SearchUsers()
	{
		Console.Clear();
		Console.WriteLine("=====~* SEARCH USERS *~=====");
		Console.WriteLine("Type /a to abort.\n");
		Console.Write("Search (username, name, or email): ");

		string? query = Console.ReadLine()?.Trim();
		if (string.IsNullOrWhiteSpace(query) || query == "/a")
			return;

		var matches = _users
			.GetAll()
			.Where(u => !u.IsRemoved())
			.Where(u =>
				(u.Username?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
				u.FullName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
				u.Email.Contains(query, StringComparison.OrdinalIgnoreCase))
			.ToArray();

		Console.WriteLine();
		PrintUsers(matches);
		Pause();
	}

	static void PrintUsers(User[] users)
	{
		if (users.Length == 0)
		{
			Console.WriteLine("No users found.");
			return;
		}

		foreach (var u in users)
			Console.WriteLine($"#{u.Id,-4} {u.Username,-16} {u.FullName,-20} {u.Email,-28} {u.Address}");
	}

	static void Pause()
	{
		Console.WriteLine("\nPress any key to continue...");
		Console.ReadKey(intercept: true);
	}
}