using Hamstra.Core.Contracts;
using Hamstra.Terminal.Shared;
using RiverScenes;

namespace Hamstra.Terminal.Scenes;

class SAuctions : IScene
{
	readonly IAuctionService _auctions;
	SceneTransition? _deferredTransition;

	Menu _menuGuest = null!;
	Menu _menuUser = null!;
	Menu _currentMenu = null!;

	public SAuctions(IAuctionService auctions)
	{
		_auctions = auctions;
	}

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
			Console.WriteLine("Auctions\n");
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
			new(ConsoleKey.B, "Browse auctions", () => _deferredTransition = new SceneTransition.Push(SceneRepository.BrowseAuctions)),
			new(ConsoleKey.Escape, "Back", () => _deferredTransition = new SceneTransition.Pop()),
		]);

		_menuUser = new([
			new(ConsoleKey.B, "Browse auctions", () => _deferredTransition = new SceneTransition.Push(SceneRepository.BrowseAuctions)),
			new(ConsoleKey.C, "Create auction", () => _deferredTransition = new SceneTransition.Push(SceneRepository.CreateAuction)),
			new(ConsoleKey.Escape, "Back", () => _deferredTransition = new SceneTransition.Pop()),
		]);
	}
}