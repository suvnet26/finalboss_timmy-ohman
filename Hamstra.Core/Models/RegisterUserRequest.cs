namespace Hamstra.Core.Models;

public record RegisterUserRequest(
	string Username,
	string Password,
	string FirstName,
	string LastName,
	string Address,
	string Email,
	string? SSN = null
);