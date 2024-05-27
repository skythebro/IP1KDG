using Phygital.Domain.Themes;
using Phygital.Domain.Users;

namespace Phygital.UI.Models;

public class SubThemeGuideViewModel
{
    public int SubThemeId { get; set; }
    public SubTheme SubTheme { get; set; }
    public IEnumerable<Guide> AllNotLinkedGuides { get; set; }
    public IEnumerable<Guide> AlreadyLinkedGuides { get; set; }
    public string GuideId { get; set; }
}