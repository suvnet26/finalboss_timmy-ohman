using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Terminal.Shared;
using RiverScenes;

namespace Hamstra.Terminal.Scenes;

class SBrowseAuctions(IAuctionService _auctions) : IScene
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
			Console.WriteLine("=====~* BROWSE AUCTIONS *~=====");
			Console.WriteLine(GlobalState.BrowsingAs);
			Console.WriteLine();

			var auctions = _auctions.GetAll();
			PrintAuctions(auctions);

			Console.WriteLine("\nEnter an auction ID to inspect, or /a to go back.");
			Console.Write("Choice: ");
			string? input = Console.ReadLine()?.Trim();

			if (string.IsNullOrWhiteSpace(input) || input == "/a")
				return new SceneTransition.Pop();

			if (!int.TryParse(input, out int auctionId))
			{
				Console.WriteLine("Invalid ID. Press any key to continue...");
				Console.ReadKey(intercept: true);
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
			Console.WriteLine("\nPress any key to return...");
			Console.ReadKey(intercept: true);
			return;
		}

		Console.WriteLine($"Item:          {auction.Name}");
		Console.WriteLine($"Status:        {auction.Status}");
		Console.WriteLine($"Category:      {auction.Category ?? "None"}");
		Console.WriteLine($"Seller:        {(auction.Seller is not null ? $"@{auction.Seller.Username}" : $"User #{auction.SellerId}")}");
		Console.WriteLine($"Starting Bid:  {auction.StartBid:C}");
		Console.WriteLine($"Buyout Price:  {(auction.BuyoutPrice.HasValue ? $"{auction.BuyoutPrice.Value:C}" : "None")}");
		Console.WriteLine($"Ends At:       {auction.EndDate:yyyy-MM-dd HH:mm}");
		Console.WriteLine($"\nDescription:\n{auction.Description}\n");

		Console.WriteLine("--- Bid History ---");
		if (!auction.HasBids)
		{
			Console.WriteLine("No bids placed yet.");
		}
		else
		{
			Console.WriteLine($"Highest Bid:   {auction.HighestBid?.Amount:C} (by User #{auction.HighestBid?.UserId})");
			Console.WriteLine($"Total Bids:    {auction.Bids.Count}");
		}

		Console.WriteLine("\nPress any key to go back to listings...");
		Console.ReadKey(intercept: true);
	}

	static void PrintAuctions(LightAuction[] list)
	{
		if (list.Length == 0)
		{
			Console.WriteLine("No active auctions found.");
			return;
		}

		Console.WriteLine($"{"ID",-5} {"Item",-24} {"Category",-14} {"Current / Start",-18} {"Seller",-14} {"End Date"}");
		Console.WriteLine(new string('-', 85));

		foreach (var a in list)
		{
			string currentPrice = a.HighestBid.HasValue
				? $"{a.HighestBid.Value:C}"
				: $"{a.StartBid:C} (start)";

			Console.WriteLine($"#{a.Id,-4} {Truncate(a.Name, 22),-24} {Truncate(a.CategoryName, 12),-14} {currentPrice,-18} {Truncate(a.SellerUsername, 12),-14} {a.EndDate:yyyy-MM-dd}");
		}
	}

	static string Truncate(string? value, int maxLen)
	{
		if (string.IsNullOrEmpty(value)) return "-";
		return value.Length <= maxLen ? value : string.Concat(value.AsSpan(0, maxLen - 2), "..");
	}
}