using Microsoft.AspNetCore.Identity;
using Phygital.Domain.Platforms;
using Phygital.Domain.Themes;

namespace Phygital.Domain.Users;

public class Guide : IdentityUser
{
    public ICollection<GuideSubTheme> GuideSubthemes { get; set; }
    public int SubPlatformId { get; set; }
    public SubPlatform SubPlatform { get; set; }
    public Guide(){}
    
    public IEnumerable<SubTheme> GetSubThemes()
    {
        return GuideSubthemes.Select(gst => gst.SubTheme);
    }

    public void AddSubTheme(SubTheme subTheme)
    {
        GuideSubthemes.Add(new GuideSubTheme { SubTheme = subTheme, Guide = this });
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