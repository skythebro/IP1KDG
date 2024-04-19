using System.ComponentModel.DataAnnotations;

namespace UI.MVC.Models;

public class ResetPwdViewModel
{
    public string Email { get; set; }
    public string Token { get; set; }
    public string Password { get; set; }
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; }
}