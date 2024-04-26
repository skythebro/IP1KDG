using System.ComponentModel.DataAnnotations;
using Phygital.Domain.Flows;
using Phygital.Domain.Themes;

namespace Phygital.Domain.Projects;

public class SubTheme
{
    [Key] public int _id { get; set; }
    public string _name { get; set; }
    public string _description { get; set; }
    public string _content { get; set; }
    public Theme Theme { get; set; }
    public int ThemeId { get; set; }

    private List<Flow> _subThemeFlows;

    public List<Flow> subThemeFlows
    {
        get { return _subThemeFlows; }
        set { _subThemeFlows = value; }
    }

    public SubTheme(string name, string description, string content, Theme theme)
    {
        _name = name;
        _description = description;
        _content = content;
        Theme = theme;
        subThemeFlows = new List<Flow>();
    }

    public SubTheme()
    {
        subThemeFlows = new List<Flow>();
    }

    public string GetName() => _name;

    public string GetDescription() => _description;

    public string GetContent() => _content;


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