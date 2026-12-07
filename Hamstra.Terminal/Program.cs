using DotNetEnv;
using Hamstra.Core.Data;
using Hamstra.Core.Models;

namespace Hamstra.Terminal;

class Program
{
	static void Main()
	{
		// Loads all .env variables for this process. (Does not touch the OS)
		Env.TraversePath().Load();

		SqlDBConnector connector = new(
			EnvValue("Server"),
			EnvValue("Port"),
			EnvValue("User"),
			EnvValue("Password"),
			EnvValue("Database")
		);

		// SqlUserRepository userRepository = new(connector);

		// var allUsers = userRepository.GetAll();

		// Console.WriteLine("ALL Users:");
		// foreach (var u in allUsers)
		// 	Console.WriteLine($"{u.Id} ({u.Username}): {u.FullName} - {u.Address}");

		// Console.WriteLine("----------------\nAll active users:");
		// foreach (var u in allUsers.Where(u => !(u as IRemoveable).IsRemoved))
		// 	Console.WriteLine($"{u.Id} ({u.Username}): {u.FullName} - {u.Address}");
	}

	static string EnvValue(string key)
		=> Environment.GetEnvironmentVariable(key) ?? throw new KeyNotFoundException($"Environment key \"{key}\" is not defined. Is it missing from the .env file?");
}
