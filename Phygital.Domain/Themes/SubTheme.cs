using Phygital.Domain.Flows;
using Phygital.Domain.Posts;

namespace Phygital.Domain.Themes;

public class SubTheme
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Content { get; set; }
    public int ThemeId { get; set; }
    public Theme Theme { get; set; }

    public List<Flow> subThemeFlows;
    public ICollection<ReactionPost> Reactions { get; set; }
    public ICollection<ParticipantEmail> ParticipantEmails { get; set; }
    public ICollection<GuideSubTheme> GuideSubThemes { get; set; }


    public SubTheme(string name, string description, string content, Theme theme)
    {
        Name = name;
        Description = description;
        Content = content;
        Theme = theme;
        ThemeId = theme.Id;
        subThemeFlows = new List<Flow>();
    }
    
    public SubTheme(string name, string description, string content)
    {
        Name = name;
        Description = description;
        Content = content;
        Theme = null;
        subThemeFlows = new List<Flow>();
    }

    public SubTheme()
    {
        subThemeFlows = new List<Flow>();
    }

    public string GetName() => Name;

    public string GetDescription() => Description;

    public string GetContent() => Content;


    public List<Flow> GetSubThemeFlows()
    {
        return subThemeFlows;
    }

    public bool IsAnyFlowActive()
    {
        return subThemeFlows.Exists(f => f.GetStatus() == StatusType.Active);
    }

    public void AddFlow(Flow flow)
    {
        subThemeFlows.Add(flow);
    }
}