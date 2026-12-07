using RiverScenes;

namespace Hamstra.Terminal;

class SLogin : IScene
{
	public void Enter()
	{
	}

	public void Exit()
	{
	}

	public SceneTransition Run()
	{
		Console.Clear();
		Console.WriteLine("=====~* LOGIN *~=====");
		Console.WriteLine("Type /a at any prompt to abort.\n");

		Console.Write("Username: ");
		string username = Console.ReadLine()?.Trim() ?? string.Empty;
		if (username == "/a") return new SceneTransition.Pop();

		Console.Write("Password: ");
		string password = Console.ReadLine()?.Trim() ?? string.Empty;
		if (password == "/a") return new SceneTransition.Pop();

		Console.WriteLine("\nComing soon.");
		Console.WriteLine("\nPress any key to continue...");
		Console.ReadKey(intercept: true);

		return new SceneTransition.Pop();
	}
}