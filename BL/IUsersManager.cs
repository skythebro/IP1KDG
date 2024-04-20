using Domain.Users;

namespace BL;

public interface IUsersManager
{
    Task<bool> RegisterUser(string userName, string password, string email, string role, bool seeding = false, bool autoVerify = false);
    Task Logout();
    Task<string> Login(string username, string password);

    Task<string> GetCurrentUserAsync();

    Task<string> GetCurrentRoleAsync();
}