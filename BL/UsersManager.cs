using Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using System;
using System.Security.Policy;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using DAL;

namespace BL
{
    public class UsersManager : IUsersManager
    {
        private readonly UserManager<Account> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<Account> _signInManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UsersManager(UserManager<Account> userManager, RoleManager<IdentityRole> roleManager,
            SignInManager<Account> signInManager,IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _httpContextAccessor = httpContextAccessor;
        }
        
        public async Task<bool> RegisterUser(string userName, string password, string email, string role, bool seeding = false, bool autoVerify = false)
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
                        _verified = false,
                        Role = role,
                        Email = email,
                        UserName = userName,
                        SecurityStamp = Guid.NewGuid().ToString(),
                        EmailConfirmed = autoVerify,
                        PhoneNumberConfirmed = true
                    };
                    break;
                case "Manager":
                    account = new Manager
                    {
                        _userName = userName,
                        _email = email,
                        _password = password,
                        _verified = false,
                        _organisation = "test",
                        Role = role,
                        Email = email,
                        UserName = userName,
                        SecurityStamp = Guid.NewGuid().ToString(),
                        EmailConfirmed = autoVerify,
                        PhoneNumberConfirmed = true
                    };
                    break;
                case "Guide":
                    account = new Guide
                    {
                        _userName = userName,
                        _email = email,
                        _password = password,
                        _verified = false,
                        Role = role,
                        Email = email,
                        UserName = userName,
                        SecurityStamp = Guid.NewGuid().ToString(),
                        EmailConfirmed = autoVerify,
                        PhoneNumberConfirmed = true
                    };
                    break;
                default:
                    account = new User
                    {
                        _userName = userName,
                        _email = email,
                        _password = password,
                        _verified = false,
                        Role = role,
                        Email = email,
                        UserName = userName,
                        SecurityStamp = Guid.NewGuid().ToString(),
                        EmailConfirmed = autoVerify,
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

            if (!seeding)
            {
                await _signInManager.SignInAsync(account, isPersistent: false);
            }
            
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
                return "Gebruikersnaam bestaat niet";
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

            return "Success";

        }
        
        public async Task<string> GetCurrentUserAsync()
        {
            var users = await _userManager.GetUsersInRoleAsync("Guide");
            var user = users.FirstOrDefault();
            if (user != null)
            {
                
                return user._userName; // Assuming a user can have only one role
            }
            else
            {
                return null; // User not found or not logged in
            }
        }
        
        public async Task<string> GetCurrentRoleAsync()
        {
            var user = await _userManager.GetUserAsync(_httpContextAccessor.HttpContext.User);
            if (user != null)
            {
                var roles = await _userManager.GetRolesAsync(user);
                return roles.FirstOrDefault(); // Users will have only one role
            }
            else
            {
                return null; // User not found or not logged in
            }
        }
        
        
    }
}