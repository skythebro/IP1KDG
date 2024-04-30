using System.ComponentModel.DataAnnotations;

namespace Phygital.UI.Models;

public class ResetPwdViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    public string Token { get; set; }
    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; }
    [Required]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; }
}