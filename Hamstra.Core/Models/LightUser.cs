namespace Hamstra.Core.Models;

public record LightUser(
	string Username,
	string FirstName,
	string LastName)
{
	public string FullName => $"{FirstName} {LastName}";
}