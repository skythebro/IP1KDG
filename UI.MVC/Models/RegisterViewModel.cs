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
    public string _role { get; set; }
}   