using Microsoft.AspNetCore.Identity;
using Phygital.Domain.Platforms;
using Phygital.Domain.Themes;

namespace Phygital.Domain.Users;

public class Guide : IdentityUser
{
    public ICollection<GuideSubTheme> GuideSubthemes { get; set; }
    public int SubPlatformId { get; set; }
    public SubPlatform SubPlatform { get; set; }
        
}