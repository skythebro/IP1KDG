using Phygital.Domain.Platforms;

namespace Phygital.Domain.Themes;

public class Theme
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public bool State { get; set; }
    public int SubPlatformId { get; set; }
    public SubPlatform SubPlatform { get; set; }
    public ICollection<SubTheme> SubThemes { get; set; }

    public Theme(string name, string description, bool state, SubPlatform subPlatform)
    {
        Name = name;
        Description = description;
        State = state;
        SubPlatform = subPlatform;
        SubPlatformId = subPlatform.Id;
    }
    public Theme()
    {
    }
}