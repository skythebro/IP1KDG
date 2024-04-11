namespace BL;

public interface IUserManager
{
    Task<int> RegisterUser(string userName, string password, string email, bool verified, string role);
}