using System.ComponentModel.DataAnnotations;

namespace Phygital.UI.Models;

public class NewManagerViewModel
{
    [Required]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "De naam moet langer dan 3 tekens zijn en kleiner dan 30 tekens")]
    public string Name { get; set; }
    [Required]
    [EmailAddress]
    public string Mail { get; set; }
    [Required]
    public string Role { get; set; }
    public string ErrorMessage { get; set; }
    [Required(ErrorMessage = "Selecteer een sub platform.")]
    public int SubPlatformId { get; set; }

}