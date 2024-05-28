namespace Phygital.UI.Models;

public class ThemeStateUpdateModelView
{
    public ThemeStateUpdateModelView(int id, bool state)
    {
        Id = id;
        State = state;
    }

    public int Id { get; set; }
    public bool State { get; set; }
}