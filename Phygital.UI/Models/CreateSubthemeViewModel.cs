using System.ComponentModel.DataAnnotations;

namespace Phygital.UI.Models;

public class CreateSubthemeViewModel
{
    [Required]
    [StringLength(30, MinimumLength = 3,ErrorMessage = "De naam moet langer dan 3 tekens zijn")]
    public string Name { get; set; }
    [Required]
    [StringLength(100, MinimumLength = 3,ErrorMessage = "De beschrijving moet langer dan 3 tekens zijn")]
    public string Description { get; set; }
    [Required]
    [StringLength(500, MinimumLength = 3,ErrorMessage = "De inhoud moet langer dan 3 tekens zijn")]
    public string Content { get; set; }
    [Required]
    public int ThemeId { get; set; }
}