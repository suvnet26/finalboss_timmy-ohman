namespace Hamstra.Core.Models;

public record LightUser(
	int Id,
	string Username,
	string FirstName,
	string LastName)
{
	public string FullName => $"{FirstName} {LastName}";
}