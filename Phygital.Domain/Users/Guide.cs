using Microsoft.AspNetCore.Identity;
using Phygital.Domain.Themes;

namespace Phygital.Domain.Users;

public class Guide : IdentityUser
{
    public SubTheme SubTheme { get; set; }
    public Guide(){}
    
    public SubTheme GetSubTheme()
    {
        return SubTheme;
    }
    public void SetSubTheme(SubTheme subTheme)
    {
        SubTheme = subTheme;
    }
        
}