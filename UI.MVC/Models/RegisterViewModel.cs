using System.ComponentModel.DataAnnotations;

namespace UI.MVC.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Last name required")]
    public string _userName { get; set; }

    [Required] [EmailAddress] public string _email { get; set; }
    [Required]
    [DataType(DataType.Password)]
    public string _password { get; set; }

    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; }
    
    public string Role { get; set; }
}   