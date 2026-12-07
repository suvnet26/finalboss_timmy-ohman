using Hamstra.Terminal.Shared;
using RiverScenes;

namespace Hamstra.Terminal.Scenes;

class SAdmin : IScene
{
	SceneTransition? _deferredTransition;
	readonly Menu _menu;

	public SAdmin()
	{
		_menu = new([
			new(ConsoleKey.U, "Manage users", () => _deferredTransition = new SceneTransition.Push(SceneRepository.Users)),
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
			Console.WriteLine("Admin menu");
			Console.WriteLine();
			Console.WriteLine(_menu.MenuRows);

			var a = _menu.GetAction(Console.ReadKey(intercept: true).Key);
			if (a is null)
			{
				Console.WriteLine("Not a valid choice!");
				Console.WriteLine("\nPress any key to continue...");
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