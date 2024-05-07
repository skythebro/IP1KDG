using System.ComponentModel.DataAnnotations;

namespace Phygital.UI.Models;

public class NewManagerViewModel
{
    [Required]
    [StringLength(30, MinimumLength = 3)]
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