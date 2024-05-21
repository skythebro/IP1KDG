using Microsoft.AspNetCore.Identity;
using Phygital.Domain.Platforms;
using Phygital.Domain.Themes;

namespace Phygital.Domain.Users;

public class Guide : IdentityUser
{
    public int? SubThemeId { get; set; }
    public SubTheme SubTheme { get; set; }
    public int SubPlatformId { get; set; }
    public SubPlatform SubPlatform { get; set; }
    public Guide(){}
    
    public SubTheme GetSubTheme()
    {
        return SubTheme;
    }
    public void SetSubTheme(SubTheme subTheme)
    {
        SubTheme = subTheme;
    }
    
    public SubPlatform GetSubPlatform()
    {
        return SubPlatform;
    }
    public void SetSubPlatform(SubPlatform subPlatform)
    {
        SubPlatform = subPlatform;
    }
        
}