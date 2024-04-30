using System.ComponentModel.DataAnnotations;

namespace Phygital.UI.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "username is required")]
    public string UserName { get; set; }
    [Required] 
    [EmailAddress] 
    public string Email { get; set; }
    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; }
    [Required]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; }
    public string Role { get; set; }
    public string ErrorMessage { get; set; }
}   