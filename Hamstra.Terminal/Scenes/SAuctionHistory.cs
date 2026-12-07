using Hamstra.Terminal.Shared;
using RiverScenes;

namespace Hamstra.Terminal.Scenes;

class SAuctionHistory : IScene
{
	SceneTransition? _deferredTransition;
	Menu _menu = null!;

	public void Enter()
	{
		_deferredTransition = null;

		_menu = new([
			new(ConsoleKey.C, "Created auctions", () => _deferredTransition = new SceneTransition.Push(SceneRepository.CreatedAuctions)),
			new(ConsoleKey.P, "Participated auctions", () => _deferredTransition = new SceneTransition.Push(SceneRepository.ParticipatedAuctions)),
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
			Console.WriteLine("Auction History\n");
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
}