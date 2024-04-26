using System.ComponentModel.DataAnnotations;
using Phygital.Domain.Users;
using Phygital.Domain.Projects;

namespace Phygital.Domain.Themes;

public class Theme
{
    [Key]
    public int _id { get; set; }
    public string _name { get; set; }
    public string _description { get; set; }
    public bool _state { get; set; }
    public ICollection<SubTheme> SubThemes { get; set; }

    public Theme(string name, string description, bool state)
    {
        _name = name;
        _description = description;
        _state = state;
    }
}