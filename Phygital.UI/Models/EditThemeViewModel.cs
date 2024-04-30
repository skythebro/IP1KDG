using System.ComponentModel.DataAnnotations;

namespace Phygital.UI.Models;

public class EditThemeViewModel
{
    public int Id { get; set; }
    [Required]
    [StringLength(30, MinimumLength = 3)]
    public string Name { get; set; }
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Description { get; set; }
}