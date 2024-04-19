using Domain.Users;

namespace BL;

public interface IUserManager
{
    Task<bool> RegisterUser(string userName, string password, string email, bool verified, string role, bool seeding = false);
    Task Logout();
    Task<string> Login(string username, string password);

    Task<string> GetCurrentUserAsync();

    Task<string> GetCurrentRoleAsync();
}