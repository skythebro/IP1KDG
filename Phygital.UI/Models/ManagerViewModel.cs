using System.ComponentModel.DataAnnotations;

namespace Phygital.UI.Models;

public class ManagerViewModel
{
    [Required]
    public string Name { get; set; }
    public string Mail { get; set; }
    public string Role { get; set; }
    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; }
    [Required]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; }
    public string ErrorMessage { get; set; }
    
}