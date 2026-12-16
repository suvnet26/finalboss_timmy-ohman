using DotNetEnv;
using Hamstra.Core.Data;
using Hamstra.Core.Services;
using Hamstra.Terminal.Scenes;
using RiverScenes;

namespace Hamstra.Terminal;

class Program
{
	static void Main()
	{
		Env.TraversePath().Load();

		SqlDBConnector connector = new(
			EnvValue("Server"),
			EnvValue("Port"),
			EnvValue("User"),
			EnvValue("Password"),
			EnvValue("Database")
		);

		SqlUserRepository userRepository = new(connector);
		UserService userService = new(userRepository);

		SqlAuctionRepository auctionRepository = new(connector);
		AuctionService auctionService = new(auctionRepository);

		SqlBidRepository bidRepository = new(connector);
		BidService bidService = new(bidRepository, auctionRepository);

		SceneRepository.Initialize(userService, auctionService, bidService);

		Console.Clear();
		SceneManager sm = new();
		sm.Initialize(SceneRepository.Main);

		Console.WriteLine("End of main execution (success).");
	}

	static string EnvValue(string key)
		=> Environment.GetEnvironmentVariable(key)
		   ?? throw new KeyNotFoundException($"Environment key \"{key}\" is not defined. Is it missing from the .env file?");
}