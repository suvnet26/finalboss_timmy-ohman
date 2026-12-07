using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Terminal.Shared;
using RiverScenes;

namespace Hamstra.Terminal.Scenes;

class SParticipatedAuctions(IAuctionService _auctions) : IScene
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
			Console.WriteLine("=====~* PARTICIPATED AUCTIONS *~=====");
			Console.WriteLine(GlobalState.BrowsingAs);
			Console.WriteLine();

			if (GlobalState.CurrentUser is not { } currentUser)
			{
				Console.WriteLine("You must be logged in to view participated auctions.");
				Pause();
				return new SceneTransition.Pop();
			}

			var auctions = _auctions.GetAuctionsByBidder(currentUser.Id);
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

			InspectAuction(auctionId, currentUser);
		}
	}

	void InspectAuction(int id, User currentUser)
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
		Console.WriteLine($"Seller:        {(auction.Seller is not null ? $"@{auction.Seller.Username}" : $"User #{auction.SellerId}")}");
		Console.WriteLine($"Starting Bid:  {FormatSek(auction.StartBid)}");
		Console.WriteLine($"Buyout Price:  {(auction.BuyoutPrice.HasValue ? FormatSek(auction.BuyoutPrice.Value) : "None")}");
		Console.WriteLine($"Ends At:       {auction.EndDate:yyyy-MM-dd HH:mm}");

		// If Sold, compare current user against the highest bidder
		if (auction.Status == AuctionStatus.Sold)
		{
			var winner = auction.HighestBid?.Bidder;
			bool isWinner = winner?.Id == currentUser.Id;

			Console.WriteLine();
			if (isWinner)
				Console.WriteLine(">>> RESULT: YOU WON THIS AUCTION! <<<");
			else
				Console.WriteLine($">>> RESULT: SOLD to @{winner?.Username ?? "Unknown"} <<<");
		}

		Console.WriteLine($"\nDescription:\n{auction.Description}\n");

		Console.WriteLine("--- Bid History ---");
		if (!auction.HasBids)
		{
			Console.WriteLine("No bids placed.");
		}
		else
		{
			Console.WriteLine($"Highest Bid:   {FormatSek(auction.HighestBid?.Amount ?? 0)} (by @{auction.HighestBid?.Bidder?.Username})");
			Console.WriteLine($"Total Bids:    {auction.Bids.Count}");

			var userBids = auction.Bids.Where(b => b.UserId == currentUser.Id || b.Bidder?.Id == currentUser.Id).ToArray();
			if (userBids.Length > 0)
			{
				decimal userMax = userBids.Max(b => b.Amount);
				Console.WriteLine($"Your Top Bid:  {FormatSek(userMax)}");
			}
		}

		Pause();
	}

	static void PrintAuctions(LightAuction[] list)
	{
		if (list.Length == 0)
		{
			Console.WriteLine("You have not placed bids on any auctions.");
			return;
		}

		Console.WriteLine($"{"ID",-5} {"Item",-22} {"Status",-10} {"Current / Top",-18} {"End Date"}");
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