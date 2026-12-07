public interface IUserService
{
	public bool UsernameAvailable(string username);
	public bool EmailAvailable(string email);
}