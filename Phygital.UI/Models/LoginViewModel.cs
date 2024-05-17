using System.ComponentModel.DataAnnotations;

namespace Phygital.UI.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "username or email is required")]
    public string Inlog { get; set; }
    [Required(ErrorMessage = "wachtwoord is required")]
    public string Password { get; set; }
    public string ErrorMessage { get; set; }
}