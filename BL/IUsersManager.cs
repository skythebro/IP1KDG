using Domain.Users;

namespace BL;

public interface IUsersManager
{
    Task<bool> RegisterUser(string userName, string password, string email, bool verified, string role);
    Task Logout();
    Task<string> Login(string username, string password);
}