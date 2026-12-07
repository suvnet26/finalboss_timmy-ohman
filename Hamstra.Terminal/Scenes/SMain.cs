using Hamstra.Terminal.Shared;
using RiverScenes;

namespace Hamstra.Terminal.Scenes;

class SMain : IScene
{
	SceneTransition? _deferredTransition;

	Menu _menuGuest = null!;
	Menu _menuUser = null!;
	Menu _currentMenu = null!;

	public void Enter()
	{
		_deferredTransition = null;
		SetupMenus();
	}

	public void Exit()
	{
	}

	public SceneTransition Run()
	{
		while (true)
		{
			_currentMenu = GlobalState.CurrentUser is not null
				? _menuUser
				: _menuGuest;

			Console.Clear();
			Console.WriteLine("=====~* HAMSTRA *~=====");
			Console.WriteLine(GlobalState.BrowsingAs);
			Console.WriteLine("Start");
			Console.WriteLine();
			Console.WriteLine(_currentMenu.MenuRows);

			var a = _currentMenu.GetAction(Console.ReadKey(intercept: true).Key);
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

	void SetupMenus()
	{
		_menuGuest = new([
			new(ConsoleKey.A, "Auctions", () => _deferredTransition = new SceneTransition.Push(SceneRepository.Auctions)),
			new(ConsoleKey.L, "Login", () => _deferredTransition = new SceneTransition.Push(SceneRepository.Login)),
			new(ConsoleKey.R, "Register", () => _deferredTransition = new SceneTransition.Push(SceneRepository.Register)),
			new(ConsoleKey.M, "Admin menu", () => _deferredTransition = new SceneTransition.Push(SceneRepository.Admin)),
			new(ConsoleKey.Escape, "Exit", PromptExit),
	]);

		_menuUser = new([
			new(ConsoleKey.A, "Auctions", () => _deferredTransition = new SceneTransition.Push(SceneRepository.Auctions)),
			new(ConsoleKey.P, "View profile", () => _deferredTransition = new SceneTransition.Push(SceneRepository.Profile)),
			new(ConsoleKey.M, "Admin menu", () => _deferredTransition = new SceneTransition.Push(SceneRepository.Admin)),
			new(ConsoleKey.O, "Logout", Logout),
			new(ConsoleKey.Escape, "Exit", PromptExit),
	]);
	}

	void Logout()
	{
		GlobalState.CurrentUser = null;
		Console.WriteLine("\nYou have been logged out.");
		Console.WriteLine("Press any key to continue...");
		Console.ReadKey(intercept: true);
	}

	void PromptExit()
	{
		Console.Write("\nAre you sure you want to exit? (y/n): ");

		while (true)
		{
			var key = Console.ReadKey(intercept: true).Key;

			if (key == ConsoleKey.Y)
			{
				_deferredTransition = new SceneTransition.Pop();
				return;
			}

			if (key == ConsoleKey.N || key == ConsoleKey.Escape)
			{
				return;
			}
		}
	}
}