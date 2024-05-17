using System.ComponentModel.DataAnnotations;

namespace Phygital.UI.Models;

public class EditSubthemeViewModel
{
    public int Id { get; set; }
    [Required]
    [StringLength(30, MinimumLength = 3,ErrorMessage = "De naam moet langer dan 3 tekens zijn en kleiner dan 30 tekens")]
    public string Name { get; set; }
    [Required]
    [StringLength(100, MinimumLength = 3,ErrorMessage = "De beschrijving moet langer dan 3 tekens zijn en kleiner dan 100 tekens")]
    public string Description { get; set; }
    [Required]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "De inhoud moet langer dan 3 tekens zijn en kleiner dan 500 tekens")]
    public string Content { get; set; }
    [Required]
    public int ThemeId { get; set; }
}