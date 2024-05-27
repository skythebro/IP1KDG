using Phygital.Domain.Users;

namespace Phygital.Domain.Themes;

public class GuideSubTheme
{
    public int Id { get; set; }
    public string GuideId { get; set; }
    public Guide Guide { get; set; }
    public int SubThemeId { get; set; }
    public SubTheme SubTheme { get; set; }
}