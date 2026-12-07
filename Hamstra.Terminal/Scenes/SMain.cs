using RiverScenes;

namespace Hamstra.Terminal;

class SMain : IScene
{
	SceneTransition? _deferredTransition;
	readonly Menu _menu;

	public SMain()
	{
		_menu = new([
			new(ConsoleKey.L, "Login", () => _deferredTransition = new SceneTransition.Push(SceneRepository.Login)),
			new(ConsoleKey.R, "Register", () => _deferredTransition = new SceneTransition.Push(SceneRepository.Register)),
			new(ConsoleKey.A, "Admin menu", () => _deferredTransition = new SceneTransition.Push(SceneRepository.Admin)),
			new(ConsoleKey.Escape, "Exit", PromptExit),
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
			Console.WriteLine("Start");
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