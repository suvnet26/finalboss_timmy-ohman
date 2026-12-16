using Hamstra.Core.Models;

namespace Hamstra.Core.Validators;

public static class UserValidator
{
	public static bool EmailIsValid(string email)
	{
		// This just checks that we have 1 @ followed by 1 dot.
		// Kinda wrong since an email could contain a subdomain, but whatever.

		var splitOnAt = email.Split('@');
		var splitOnDot = splitOnAt.Length == 2 ? splitOnAt[2].Split('.') : [];

		return splitOnAt.Length == 2 && splitOnDot.Length == 2;
	}

	public static bool UserNameIsValid(string username)
	{
		var invalid = Path.GetInvalidFileNameChars();
		return username.Length >= 4 && !username.Any(c => invalid.Contains(c));
	}

	public static bool PasswordIsValid(string password)
	{
		return !password.StartsWith(' ') && !password.EndsWith(' ') && password.Length >= 8;
	}

	public static bool NameIsValid(string firstOrLastName)
	{
		return !firstOrLastName.StartsWith(' ') && !firstOrLastName.EndsWith(' ') && firstOrLastName.Length > 0;
	}
}