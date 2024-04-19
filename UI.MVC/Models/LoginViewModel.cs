using System.ComponentModel.DataAnnotations;

namespace UI.MVC.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "username or email is required")]
    public string Inlog { get; set; }
    public string Password { get; set; }
    public string ErrorMessage { get; set; }
}