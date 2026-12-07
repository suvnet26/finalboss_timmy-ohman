using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Terminal.Shared;
using RiverScenes;

namespace Hamstra.Terminal.Scenes;

class SCreatedAuctions(IAuctionService _auctions) : IScene
{
	public void Enter()
	{
	}

	public void Exit()
	{
	}

	public SceneTransition Run()
	{
		while (true)
		{
			Console.Clear();
			Console.WriteLine("=====~* CREATED AUCTIONS *~=====");
			Console.WriteLine(GlobalState.BrowsingAs);
			Console.WriteLine();

			if (GlobalState.CurrentUser is not { } currentUser)
			{
				Console.WriteLine("You must be logged in to view your auctions.");
				Pause();
				return new SceneTransition.Pop();
			}

			var auctions = _auctions.GetAuctionsBySeller(currentUser.Id);
			PrintAuctions(auctions);

			Console.WriteLine("\nEnter an auction ID to inspect, or /a to go back.");
			Console.Write("Choice: ");
			string? input = Console.ReadLine()?.Trim();

			if (string.IsNullOrWhiteSpace(input) || input == "/a")
				return new SceneTransition.Pop();

			if (!int.TryParse(input, out int auctionId))
			{
				Console.WriteLine("Invalid ID.");
				Pause();
				continue;
			}

			InspectAuction(auctionId);
		}
	}

	void InspectAuction(int id)
	{
		Console.Clear();
		Console.WriteLine($"=====~* AUCTION #{id} *~=====\n");

		var auction = _auctions.GetById(id);
		if (auction is null)
		{
			Console.WriteLine($"Auction #{id} not found.");
			Pause();
			return;
		}

		Console.WriteLine($"Item:          {auction.Name}");
		Console.WriteLine($"Status:        {auction.Status}");
		Console.WriteLine($"Category:      {auction.Category ?? "None"}");
		Console.WriteLine($"Starting Bid:  {FormatSek(auction.StartBid)}");
		Console.WriteLine($"Buyout Price:  {(auction.BuyoutPrice.HasValue ? FormatSek(auction.BuyoutPrice.Value) : "None")}");
		Console.WriteLine($"Ends At:       {auction.EndDate:yyyy-MM-dd HH:mm}");
		Console.WriteLine($"\nDescription:\n{auction.Description}\n");

		Console.WriteLine("--- Bid History ---");
		if (!auction.HasBids)
		{
			Console.WriteLine("No bids placed yet.");
		}
		else
		{
			Console.WriteLine($"Highest Bid:   {FormatSek(auction.HighestBid?.Amount ?? 0)} (by @{auction.HighestBid?.Bidder?.Username})");
			Console.WriteLine($"Total Bids:    {auction.Bids.Count}");
		}

		Pause();
	}

	static void PrintAuctions(LightAuction[] list)
	{
		if (list.Length == 0)
		{
			Console.WriteLine("You have not created any auctions.");
			return;
		}

		Console.WriteLine($"{"ID",-5} {"Item",-22} {"Status",-10} {"Current / Start",-18} {"End Date"}");
		Console.WriteLine(new string('-', 68));

		foreach (var a in list)
		{
			string currentPrice = a.HighestBid.HasValue
				? FormatSek(a.HighestBid.Value)
				: $"{FormatSek(a.StartBid)} (start)";

			Console.WriteLine($"#{a.Id,-4} {Truncate(a.Name, 20),-22} {a.Status,-10} {currentPrice,-18} {a.EndDate:yyyy-MM-dd}");
		}
	}

	static string FormatSek(decimal amount) => $"{amount:N0} SEK";

	static string Truncate(string? value, int maxLen)
	{
		if (string.IsNullOrEmpty(value)) return "-";
		return value.Length <= maxLen ? value : string.Concat(value.AsSpan(0, maxLen - 2), "..");
	}

	static void Pause()
	{
		Console.WriteLine("\nPress any key to continue...");
		Console.ReadKey(intercept: true);
	}
}