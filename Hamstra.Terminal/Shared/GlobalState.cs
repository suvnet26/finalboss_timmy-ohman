using Hamstra.Core.Models;

namespace Hamstra.Terminal.Shared;

// This class is just a quick and dirty way to keep track of stuff in RAM.
// Things like the currently logged in user and such. It's not the best way to 
// go about it, and it's quite rigid, but works for a school project.

public static class GlobalState
{
	public static User? CurrentUser { get; set; }

	public static string BrowsingAs
		=> CurrentUser is User u ? $"Browsing as @{u.Username}." : "Browsing as Guest.";

}