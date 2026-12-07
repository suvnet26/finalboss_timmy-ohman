using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;
using Hamstra.Terminal.Shared;
using RiverScenes;

namespace Hamstra.Terminal.Scenes;

// TODO: Add Category service and use in this flow.
// We must be able to see what available auction categories there are.

class SCreateAuction(IAuctionService _auctions) : IScene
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
		Console.WriteLine("=====~* CREATE AUCTION *~=====");
		Console.WriteLine("Type /a at any prompt to abort.\n");

		if (GlobalState.CurrentUser is not { } currentUser)
		{
			Console.WriteLine("You must be logged in to create an auction.");
			Console.WriteLine("\nPress any key to return...");
			Console.ReadKey(intercept: true);
			return new SceneTransition.Pop();
		}

		string name;
		while (true)
		{
			name = Prompt("Item Name");
			if (name == "/a") return new SceneTransition.Pop();
			if (!string.IsNullOrWhiteSpace(name)) break;
			Console.WriteLine("Name cannot be empty.\n");
		}

		string description = Prompt("Description");
		if (description == "/a") return new SceneTransition.Pop();

		int categoryId;
		while (true)
		{
			string input = Prompt("Category ID (number)");
			if (input == "/a") return new SceneTransition.Pop();
			if (int.TryParse(input, out categoryId) && categoryId > 0) break;
			Console.WriteLine("Please enter a valid numeric Category ID.\n");
		}

		decimal startBid;
		while (true)
		{
			string input = Prompt("Starting Bid");
			if (input == "/a") return new SceneTransition.Pop();
			if (decimal.TryParse(input, out startBid) && startBid >= 0) break;
			Console.WriteLine("Please enter a valid numeric starting bid.\n");
		}

		decimal? buyoutPrice = null;
		while (true)
		{
			string input = Prompt("Buyout Price (optional, Enter to skip)");
			if (input == "/a") return new SceneTransition.Pop();
			if (string.IsNullOrWhiteSpace(input)) break;

			if (decimal.TryParse(input, out decimal parsedBuyout) && parsedBuyout > startBid)
			{
				buyoutPrice = parsedBuyout;
				break;
			}
			Console.WriteLine("Buyout price must be higher than the starting bid.\n");
		}

		int durationDays;
		while (true)
		{
			string input = Prompt("Duration in days (e.g., 3, 7, 14)");
			if (input == "/a") return new SceneTransition.Pop();
			if (int.TryParse(input, out durationDays) && durationDays > 0) break;
			Console.WriteLine("Please enter a positive whole number of days.\n");
		}

		DateTime now = DateTime.UtcNow;
		DateTime endDate = now.AddDays(durationDays);

		// Right now we dont have a flow for drafts
		// And we might nvere have tbh.
		var request = new CreateAuctionRequest(
			SellerId: currentUser.Id,
			CategoryId: categoryId,
			StatusId: (int)AuctionStatus.Active,
			Name: name,
			Description: description,
			StartBid: startBid,
			BuyoutPrice: buyoutPrice,
			StartDate: now,
			EndDate: endDate
		);

		var response = _auctions.CreateAuction(request);

		Console.WriteLine();
		if (response.Status == ResponseStatus.Success && response.Payload is { } created)
			Console.WriteLine($"Auction \"{created.Name}\" created successfully with ID #{created.Id}!");
		else
			Console.WriteLine($"Failed to create auction: {response.Message}");

		Console.WriteLine("\nPress any key to continue...");
		Console.ReadKey(intercept: true);

		return new SceneTransition.Pop();
	}

	static string Prompt(string label)
	{
		Console.Write($"{label}: ");
		return Console.ReadLine()?.Trim() ?? string.Empty;
	}
}