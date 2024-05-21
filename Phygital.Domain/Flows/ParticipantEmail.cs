using Phygital.Domain.Themes;

namespace Phygital.Domain.Flows;

public class ParticipantEmail
{
    public int Id { get; set; }
    public string Email { get; set; }
    public int SubThemeId { get; set; }
    public SubTheme SubTheme { get; set; }
}