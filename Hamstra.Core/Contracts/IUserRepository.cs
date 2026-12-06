using Hamstra.Core.Models;

namespace Hamstra.Core.Contracts;

public interface IUserRepository
{
	IEnumerable<User> GetAll();
	User? GetById(int id);

	// TODO: Add more business layer endpoints here later
	// Like: RegisterNew, Remove, etc..
}