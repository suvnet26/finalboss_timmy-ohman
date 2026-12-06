using Hamstra.Core.Models;

namespace Hamstra.Core.Contracts;

public interface IUserRepository
{
	User? GetById(int id);
	IEnumerable<User> GetAll();

	// TODO: Add more business layer endpoints here later
	// Like: RegisterNew, Remove, etc..
	// Can't be bothered to add it all right away cause then I would need to 
	// add it in the SqlUserRepository before I can even test if anything works.
}