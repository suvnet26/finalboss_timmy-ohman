using DotNetEnv;
using Hamstra.Core.Data;
using Hamstra.Core.Models;
using Hamstra.Core.Results;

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

		SqlUserRepository userRepository = new(connector);

		var allUsers = userRepository.GetAll();

		Console.WriteLine("ALL Users:");
		foreach (var u in allUsers)
			Console.WriteLine($"{u.Id} ({u.Username}): {u.FullName} - {u.Address}");

		Console.Write("First name: ");
		string fn = Console.ReadLine()!;
		Console.Write("Last name: ");
		string ln = Console.ReadLine()!;
		Console.Write("Username: ");
		string un = Console.ReadLine()!;
		Console.Write("Email: ");
		string em = Console.ReadLine()!;
		Console.Write("SSN: ");
		string ssn = Console.ReadLine()!;

		var response = userRepository.RegisterUser(new User()
		{
			FirstName = fn,
			LastName = ln,
			Username = un,
			PasswordHash = "weewoo",
			Email = em,
			SSN = ssn,
			CreatedAt = DateTime.Now,
			UpdatedAt = DateTime.Now
		});

		if (response.Status != ResponseStatus.Success)
			Console.WriteLine(response.Message);

	}

	static string EnvValue(string key)
		=> Environment.GetEnvironmentVariable(key) ?? throw new KeyNotFoundException($"Environment key \"{key}\" is not defined. Is it missing from the .env file?");
}
