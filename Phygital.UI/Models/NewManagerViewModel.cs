using System.ComponentModel.DataAnnotations;

namespace Phygital.UI.Models;

public class NewManagerViewModel
{
    [Required]
    public string Name { get; set; }
    [Required]
    public string Mail { get; set; }
    public string Role { get; set; }
    public string ErrorMessage { get; set; }
}