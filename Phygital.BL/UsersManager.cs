using System.Security.Claims;
using Phygital.Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Phygital.DAL;
using Phygital.Domain.Platforms;
using Phygital.Domain.Themes;

namespace Phygital.BL
{
    public class UsersManager : IUsersManager
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILookupNormalizer _normalizer;
        private readonly IUserRepository _userRepository;

        public UsersManager(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager,
            SignInManager<IdentityUser> signInManager,IHttpContextAccessor httpContextAccessor, ILookupNormalizer normalizer, IUserRepository userRepository)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _httpContextAccessor = httpContextAccessor;
            _normalizer = normalizer;
            _userRepository = userRepository;
        }
        
        public async Task<bool> RegisterUser(string userName, string password, string email, string role, SubPlatform subPlatform,bool seeding = false, bool autoVerify = false)
        {
            var userExist = await _userManager.FindByNameAsync(userName);
            if (userExist != null)
            {
                return false;
            }
            
            var userExist2 = await _userManager.FindByEmailAsync(email);
            if (userExist2 != null)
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
                        NormalizedEmail = _normalizer.NormalizeEmail(email),
                        UserName = userName,
                        NormalizedUserName = _normalizer.NormalizeName(userName),
                        SecurityStamp = Guid.NewGuid().ToString(),
                        EmailConfirmed = autoVerify,
                        PhoneNumberConfirmed = true
                    };
                    break;
                case "Manager":
                    account = new Manager
                    {
                        Email = email,
                        NormalizedEmail = _normalizer.NormalizeEmail(email),
                        UserName = userName,
                        NormalizedUserName = _normalizer.NormalizeName(userName),
                        SecurityStamp = Guid.NewGuid().ToString(),
                        EmailConfirmed = autoVerify,
                        PhoneNumberConfirmed = true,
                        SubPlatform = subPlatform
                    };
                    break;
                case "Guide":
                    account = new Guide{
                        Email = email,
                        NormalizedEmail = _normalizer.NormalizeEmail(email),
                        UserName = userName,
                        NormalizedUserName = _normalizer.NormalizeName(userName),
                        SecurityStamp = Guid.NewGuid().ToString(),
                        EmailConfirmed = autoVerify,
                        PhoneNumberConfirmed = true,
                        SubPlatform = subPlatform
                    };
                    break;
                default:
                    account = new User
                    {
                        Email = email,
                        NormalizedEmail = _normalizer.NormalizeEmail(email),
                        UserName = userName,
                        NormalizedUserName = _normalizer.NormalizeName(userName),
                        SecurityStamp = Guid.NewGuid().ToString(),
                        EmailConfirmed = autoVerify,
                        PhoneNumberConfirmed = true,
                        SubPlatform = subPlatform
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
        
        public async Task<string> GetCurrentUserAsync()
        {
            var users = await _userManager.GetUsersInRoleAsync("Guide");
            var user = users.FirstOrDefault();
            if (user != null)
            {
                
                return user.UserName; // Assuming a user can have only one role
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
        
        public async Task<int> GetSubplatformByUser(ClaimsPrincipal user)
        {
            foreach (var claim in user.Claims)
            {
                Console.WriteLine($"Claim Type: {claim.Type}, Claim Value: {claim.Value}");
            }
            var currentUser = await _userManager.GetUserAsync(user);
            if (currentUser != null)
            {
                if (currentUser is User || currentUser is Manager || currentUser is Guide)
                {
                    return (currentUser as dynamic).SubPlatformId;
                }
            }
            return 0;
        }

        public IEnumerable<Guide> GetGuidesNotLinkedToSubplatform(int subplatformId, int subThemeId)
        {
            return _userRepository.ReadGuideNotLinkedToSubplatform(subplatformId, subThemeId);
        }
        
        public IEnumerable<Guide> GetGuidesLinkedToSubplatform(int subplatformId, int subThemeId)
        {
            return _userRepository.ReadGuideLinkedToSubplatform(subplatformId, subThemeId);
        }

        public void LinkGuideToSubTheme(string guideId, int subThemeId)
        {
            GuideSubTheme gst = new GuideSubTheme
            {
                GuideId = guideId,
                SubThemeId = subThemeId
            };
            
            _userRepository.CreateGuideSubTheme(gst);
        }

        public void UnlinkGuideToSubTheme(string guideId, int subThemeId)
        {
            _userRepository.DeleteGuideSubTheme(guideId, subThemeId);
        }
    }
}