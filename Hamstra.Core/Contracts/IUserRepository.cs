using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Core.Contracts;

public interface IUserRepository
{
	User[] GetAll();
	User? GetById(int id);
	User? GetByUsername(string username);
	User? GetByEmail(string email);

	Response RegisterUser(User user);

	bool UsernameAvailable(string username);
	bool EmailAvailable(string email);

	// TODO: Add more business layer endpoints here later
	// Like: RegisterNew, Remove, etc..
}