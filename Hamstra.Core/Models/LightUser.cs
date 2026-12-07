namespace Hamstra.Core.Models;

public class LightUser
{
	public int Id { get; set; }
	public string Username { get; set; } = string.Empty;
	public string FirstName { get; set; } = string.Empty;
	public string LastName { get; set; } = string.Empty;
	public string FullName => $"{FirstName} {LastName}";
}