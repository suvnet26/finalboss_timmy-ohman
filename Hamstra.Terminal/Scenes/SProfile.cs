using Hamstra.Terminal.Shared;
using RiverScenes;

namespace Hamstra.Terminal.Scenes;

class SProfile : IScene
{
	SceneTransition? _deferredTransition;
	Menu _menu = null!;

	public void Enter()
	{
		_deferredTransition = null;

		_menu = new([
			new(ConsoleKey.H, "Auction history", () => _deferredTransition = new SceneTransition.Push(SceneRepository.AuctionHistory)),
			new(ConsoleKey.S, "Settings", () => _deferredTransition = new SceneTransition.Push(SceneRepository.Settings)),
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
			Console.WriteLine("My Account\n");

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
}