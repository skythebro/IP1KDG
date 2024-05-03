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
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{6,}$", ErrorMessage = "Password must be at least 6 characters and contain at least 1 uppercase letter, 1 lowercase letter, 1 digit and 1 special character.")]
    public string Password { get; set; }
    [Required]
    [DataType(DataType.Password)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{6,}$", ErrorMessage = "Password must be at least 6 characters and contain at least 1 uppercase letter, 1 lowercase letter, 1 digit and 1 special character.")]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; }
    public string Role { get; set; }
    public int SubPlatformId { get; set; }
    public string ErrorMessage { get; set; }
}   