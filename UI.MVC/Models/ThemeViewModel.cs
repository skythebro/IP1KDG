using System.ComponentModel.DataAnnotations;

namespace UI.MVC.Models;

public class ThemeViewModel
{
    [Required]
    public string Name { get; set; }
    [Required]
    public string Description { get; set; }
}