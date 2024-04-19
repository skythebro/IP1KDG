using System.ComponentModel.DataAnnotations;

namespace UI.MVC.Models;

public class ResetPwdViewModel
{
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