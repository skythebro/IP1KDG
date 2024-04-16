using Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using System;
using System.Net;
using System.Net.Mail;
using System.Security.Policy;
using System.Threading.Tasks;
using DAL;

namespace BL
{
    public class UsersesManager : IUsersManager
    {
        private readonly UserManager<Account> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<Account> _signInManager;

        public UsersesManager(UserManager<Account> userManager, RoleManager<IdentityRole> roleManager,
            SignInManager<Account> signInManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
        }

        public async Task<bool> RegisterUser(string userName, string password, string email, bool verified, string role)
        {
            var userExist = await _userManager.FindByNameAsync(email);
            if (userExist != null)
            {
                return false;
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
            String result;
            var user = await _userManager.FindByNameAsync(username);
            
            if (user == null)
            {
                return "Usernaam bestaat niet";
            }

            if (!await _userManager.CheckPasswordAsync(user, password))
            {
                return "Foutief wachtwoord";
            }

            var signInUser = await _signInManager.PasswordSignInAsync(user, password, false, true);

            if (!signInUser.Succeeded)
            {
                return "Login mislukt";
            }

            return "Succesvol ingelogd";

        }
    }
}