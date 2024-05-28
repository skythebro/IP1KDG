using System.Security.Claims;
using Phygital.Domain.Platforms;
using Phygital.Domain.Users;

namespace Phygital.BL;

public interface IUsersManager
{
    Task<bool> RegisterUser(string userName, string password, string email, string role,SubPlatform subPlatform ,bool seeding = false, bool autoVerify = false);
    Task Logout();
    Task<string> Login(string username, string password);

    Task<string> GetCurrentUserAsync();

    Task<string> GetCurrentRoleAsync();
    Task<int> GetSubplatformByUser(ClaimsPrincipal user);
    IEnumerable<Guide> GetGuidesNotLinkedToSubplatform(int subplatformId, int subThemeId);
    IEnumerable<Guide> GetGuidesLinkedToSubplatform(int subplatformId, int subThemeId);
    public void LinkGuideToSubTheme(string guideId, int subThemeId);
    public void UnlinkGuideToSubTheme(string guideId, int subThemeId);
    public void RemoveGuideSubThemes(string id);
}