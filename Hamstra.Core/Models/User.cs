namespace Hamstra.Core.Models;

public class User : IAuditable, IRemoveable
{
	public int Id { get; set; }
	public string? Username { get; set; } = string.Empty;
	public string? PasswordHash { get; set; } = string.Empty;
	public string FirstName { get; set; } = string.Empty;
	public string LastName { get; set; } = string.Empty;
	public string FullName => $"{FirstName} {LastName}";
	public string Address { get; set; } = string.Empty;
	public string? SSN { get; set; } = null;

	public DateTime CreatedAt { get; set; } = DateTime.Now;
	public DateTime UpdatedAt { get; set; } = DateTime.Now;
	public DateTime? RemovedAt { get; set; } = null;

	/// <summary>Returns the user as a soft-deleted row. Meaning GDPR fields are cleared.</summary>
	/// <remarks>Does not mutate the original object.</remarks>
	public User AsRemoved() => new()
	{
		Id = Id,
		Username = null,
		PasswordHash = null,
		FirstName = "REMOVED",
		LastName = "USER",
		CreatedAt = CreatedAt,
		UpdatedAt = DateTime.Now,
		RemovedAt = DateTime.Now
	};
}