using Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace BL
{
    public class UsersManager : IUsersManager
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public UsersManager(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager,
            SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
        }

        public async Task<bool> RegisterUser(string userName, string password, string email, string role)
        {
            var userExist = await _userManager.FindByNameAsync(email);
            if (userExist != null)
            {
                return false;
            }

            IdentityUser account;
            switch (role)
            {
                case "PlatformManager":
                    account = new PlatformManager
                    {
                        Email = email,
                        UserName = userName,
                        SecurityStamp = Guid.NewGuid().ToString(),
                        EmailConfirmed = false,
                        PhoneNumberConfirmed = true
                    };
                    break;
                case "Manager":
                    account = new Manager
                    {
                        _organisation = "test",
                        Email = email,
                        UserName = userName,
                        SecurityStamp = Guid.NewGuid().ToString(),
                        EmailConfirmed = false,
                        PhoneNumberConfirmed = true
                    };
                    break;
                case "Guide":
                    account = new Guide
                    {
                        Email = email,
                        UserName = userName,
                        SecurityStamp = Guid.NewGuid().ToString(),
                        EmailConfirmed = false,
                        PhoneNumberConfirmed = true
                    };
                    break;
                default:
                    account = new User
                    {
                        Email = email,
                        UserName = userName,
                        SecurityStamp = Guid.NewGuid().ToString(),
                        EmailConfirmed = false,
                        PhoneNumberConfirmed = true
                    };
                    break;
            }

            var result = await _userManager.CreateAsync(account, password);
            if (!result.Succeeded)
            {
                return false;
            }

            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole(role));
            }

            await _userManager.AddToRoleAsync(account, role);

            await _signInManager.SignInAsync(account, isPersistent: false);

            return true;
        }

        public async Task Logout()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<string> Login(string username, string password)
        {
            var user = await _userManager.FindByNameAsync(username);

            if (user == null)
            {
                user = await _userManager.FindByEmailAsync(username);
            }

            if (user == null)
            {
                return "User not found.";
            }

            if (!await _userManager.CheckPasswordAsync(user, password))
            {
                return "Invalid password.";
            }

            var signInUser = await _signInManager.PasswordSignInAsync(user, password, false, true);

            if (!signInUser.Succeeded)
            {
                return "Failed to sign in.";
            }

            return "";

        }
    }
}