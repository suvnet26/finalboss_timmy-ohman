using Hamstra.Core.Contracts;
using Hamstra.Core.Models;
using Hamstra.Core.Results;
using Hamstra.Core.Validators;
using Hamstra.Terminal.Shared;
using RiverScenes;

namespace Hamstra.Terminal.Scenes;

class SBrowseAuctions(IAuctionService _auctions, IBidService _bids) : IScene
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
		while (true)
		{
			Console.Clear();
			Console.WriteLine($"=====~* AUCTION #{id} *~=====");
			Console.WriteLine(GlobalState.BrowsingAs);
			Console.WriteLine();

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

			Console.WriteLine("\n-----------------------");

			bool canBid = GlobalState.CurrentUser is { } user
				&& auction.Status == AuctionStatus.Active
				&& auction.SellerId != user.Id;

			if (canBid)
				Console.WriteLine("[B] Place bid   [Esc] Back to listings");
			else
				Console.WriteLine("[Esc] Back to listings");

			var key = Console.ReadKey(intercept: true).Key;

			if (key == ConsoleKey.Escape)
				return;

			if (key == ConsoleKey.B && canBid)
				PlaceBidFlow(auction);
		}
	}

	void PlaceBidFlow(Auction auction)
	{
		if (GlobalState.CurrentUser is not { } currentUser)
			return;

		decimal currentHighest = auction.HighestBid?.Amount ?? auction.StartBid;
		Console.WriteLine($"\nCurrent minimum to beat: {FormatSek(currentHighest)}");

		if (auction.BuyoutPrice.HasValue)
			Console.WriteLine($"Buyout price:            {FormatSek(auction.BuyoutPrice.Value)}");

		var bidder = new LightUser() { Id = currentUser.Id, Username = currentUser.Username ?? "USER NOT FOUND" };
		AddBidRequest request;

		while (true)
		{
			Console.Write("Enter bid amount (or /a to abort): ");
			string? input = Console.ReadLine()?.Trim();

			if (string.IsNullOrWhiteSpace(input) || input == "/a")
				return;

			if (!decimal.TryParse(input, out decimal amount))
			{
				Console.WriteLine("Invalid amount. Please enter a numeric value.\n");
				continue;
			}

			request = new AddBidRequest(
				auctionId: auction.Id,
				amount: amount,
				bidder: bidder,
				createdAt: DateTime.UtcNow
			);

			if (!BidValidator.BidRequestIsValid(request))
			{
				Console.WriteLine("Invalid bid request (amount must be greater than 0).\n");
				continue;
			}

			break;
		}

		var response = _bids.AddBid(request);

		Console.WriteLine();
		if (response.Status == ResponseStatus.Success)
			Console.WriteLine($"Placed bid: {response.Message}");
		else
			Console.WriteLine($"Could not place bid: {response.Message}");

		Pause();
	}

	static void PrintAuctions(LightAuction[] list)
	{
		if (list.Length == 0)
		{
			Console.WriteLine("No active auctions found.");
			return;
		}

		Console.WriteLine($"{"ID",-5} {"Item",-24} {"Category",-14} {"Current / Start",-20} {"Seller",-14} {"End Date"}");
		Console.WriteLine(new string('-', 87));

		foreach (var a in list)
		{
			string currentPrice = a.HighestBid.HasValue
				? FormatSek(a.HighestBid.Value)
				: $"{FormatSek(a.StartBid)} (start)";

			Console.WriteLine($"#{a.Id,-4} {Truncate(a.Name, 22),-24} {Truncate(a.CategoryName, 12),-14} {currentPrice,-20} {Truncate(a.SellerUsername, 12),-14} {a.EndDate:yyyy-MM-dd}");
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