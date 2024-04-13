using Domain.Users;
using Microsoft.AspNetCore.Identity;
using System;
using System.Threading.Tasks;

namespace BL
{
    public class UsersManager : IUserManager
    {
        private readonly UserManager<Account> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersManager(UserManager<Account> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _roleManager = roleManager ?? throw new ArgumentNullException(nameof(roleManager));
        }

        public async Task<int> RegisterUser(string userName, string password, string email, bool verified, string role)
        {
            var userExist = await _userManager.FindByNameAsync(email);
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
                        UserName = userName,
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
                        UserName = userName,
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
                        UserName = userName,                  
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
                        UserName = userName,
                        SecurityStamp = Guid.NewGuid().ToString(),
                        EmailConfirmed = true,
                        PhoneNumberConfirmed = true
                    };
                    break;
            }

            var result = await _userManager.CreateAsync(account, password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    // Log or inspect the error messages
                    Console.WriteLine($"Error: {error.Code}, {error.Description}");
                }
                return 1;
            }

            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole(role));
            }

            await _userManager.AddToRoleAsync(account, role);

            return 2;
        }
    }
}
