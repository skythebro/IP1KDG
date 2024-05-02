namespace Phygital.Domain.Themes;

public class Theme
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public bool State { get; set; }
    public ICollection<SubTheme> SubThemes { get; set; }

    public Theme(string name, string description, bool state)
    {
        Name = name;
        Description = description;
        State = state;
    }
    
    public Theme()
    {
    }
}