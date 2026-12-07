using Hamstra.Core.Contracts;

namespace Hamstra.Terminal;

static class SceneRepository
{
	public static SMain Main { get; private set; } = null!;
	public static SLogin Login { get; private set; } = null!;
	public static SRegister Register { get; private set; } = null!;
	public static SAdmin Admin { get; private set; } = null!;
	public static SUsers Users { get; private set; } = null!;

	public static void Initialize(IUserService userService)
	{
		Main = new SMain();
		Login = new SLogin();
		Register = new SRegister(userService);
		Admin = new SAdmin();
		Users = new SUsers(userService);
	}
}