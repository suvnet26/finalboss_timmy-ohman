using Hamstra.Core.Contracts;

namespace Hamstra.Core.Models;

public class User : IAuditable, IRemoveable
{
	public int Id { get; set; }
	public string? Username { get; set; } = null;
	public string? PasswordHash { get; set; } = null;
	public string FirstName { get; set; } = string.Empty;
	public string LastName { get; set; } = string.Empty;
	public string FullName => $"{FirstName} {LastName}";
	public string Email { get; set; } = string.Empty;
	public string Address { get; set; } = string.Empty;
	public string? SSN { get; set; } = null;

	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
	public DateTime? RemovedAt { get; set; } = null;

	/// <summary>Returns the user as a soft-deleted row. Meaning GDPR fields are cleared.</summary>
	/// <remarks>Does not mutate the original object.</remarks>
	public User AsRemoved() => new()
	{
		Id = Id,
		FirstName = "REMOVED",
		LastName = "USER",
		CreatedAt = CreatedAt,
		UpdatedAt = DateTime.Now,
		RemovedAt = DateTime.Now
	};
}