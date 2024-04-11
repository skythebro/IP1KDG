using Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace BL;

public class UsersManager : IUserManager
{
    public UserManager<Account> _UserManager;


    public async Task<int> RegisterUser(string userName, string password, string email, bool verified,
        string role)
    {
        var userExist = await _UserManager.FindByNameAsync(email);
        if (userExist != null)
        {
            return 0;
        }

        Account account;
        switch (role)
        {
            case "PlatformManager":
                account = new PlatformManager
                {
                    _userName = userName,
                    _email = email,
                    _password = password,
                    _verified = true,
                    Role = role,
                    Email = email,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true
                };
                break;
            case "Manager":
                account = new Manager
            {
                _userName = userName,
                _email = email,
                _password = password,
                _verified = true,
                _organisation = "test",
                Role = role,
                Email = email,
                SecurityStamp = Guid.NewGuid().ToString(),
                EmailConfirmed = true,
                PhoneNumberConfirmed = true
            };
                break;
            case "Guide":
                account = new Guide
                {
                    _userName = userName,
                    _email = email,
                    _password = password,
                    _verified = true,
                    Role = role,
                    Email = email,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true
                };
                break;
            default:
                account = new User
                {
                    _userName = userName,
                    _email = email,
                    _password = password,
                    _verified = true,
                    Role = role,
                    Email = email,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true
                };
                break;
        }

            var result = await _UserManager.CreateAsync(account, password);
        if (!result.Succeeded)
        {
            return 1;
        }

        await _UserManager.AddToRoleAsync(account, role);

        return 2;
    }
}