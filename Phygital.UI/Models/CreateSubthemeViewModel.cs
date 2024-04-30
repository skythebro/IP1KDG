using System.ComponentModel.DataAnnotations;

namespace Phygital.UI.Models;

public class CreateSubthemeViewModel
{
    [Required]
    [StringLength(30, MinimumLength = 3)]
    public string Name { get; set; }
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Description { get; set; }
    [Required]
    [StringLength(500, MinimumLength = 3)]
    public string Content { get; set; }
    [Required]
    public int ThemeId { get; set; }
}