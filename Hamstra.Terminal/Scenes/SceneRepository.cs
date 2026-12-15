using Hamstra.Core.Contracts;

namespace Hamstra.Terminal.Scenes;

static class SceneRepository
{
	public static SMain Main { get; private set; } = null!;
	public static SLogin Login { get; private set; } = null!;
	public static SRegister Register { get; private set; } = null!;
	public static SAdmin Admin { get; private set; } = null!;
	public static SUsers Users { get; private set; } = null!;
	public static SProfile Profile { get; private set; } = null!;
	public static SSettings Settings { get; private set; } = null!;
	public static SAuctionHistory AuctionHistory { get; private set; } = null!;
	public static SCreatedAuctions CreatedAuctions { get; private set; } = null!;
	public static SParticipatedAuctions ParticipatedAuctions { get; private set; } = null!;
	public static SAuctions Auctions { get; private set; } = null!;
	public static SBrowseAuctions BrowseAuctions { get; private set; } = null!;
	public static SCreateAuction CreateAuction { get; private set; } = null!;

	public static void Initialize(IUserService userService, IAuctionService auctionService, IBidService bidService)
	{
		Main = new SMain();
		Login = new SLogin(userService);
		Register = new SRegister(userService);
		Admin = new SAdmin();
		Users = new SUsers(userService);
		Profile = new SProfile();
		Settings = new SSettings(userService);
		AuctionHistory = new SAuctionHistory();
		CreatedAuctions = new SCreatedAuctions(auctionService);
		ParticipatedAuctions = new SParticipatedAuctions(auctionService);
		Auctions = new SAuctions(auctionService);
		BrowseAuctions = new SBrowseAuctions(auctionService, bidService);
		CreateAuction = new SCreateAuction(auctionService);
	}
}