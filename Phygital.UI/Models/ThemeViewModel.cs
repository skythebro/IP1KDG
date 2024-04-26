using System.ComponentModel.DataAnnotations;

namespace Phygital.UI.Models;

public class ThemeViewModel
{
    [Required]
    public string Name { get; set; }
    [Required]
    public string Description { get; set; }
}