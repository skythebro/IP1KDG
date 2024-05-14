using System.ComponentModel.DataAnnotations;

namespace Phygital.UI.Models;

public class ManagerViewModel
{
    [Required]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "Name must be longer than 3 characters and shorter than 30 characters")]
    public string Name { get; set; }
    [Required]
    [EmailAddress]
    public string Mail { get; set; }
    [Required]
    public string Role { get; set; }
    [Required]
    [DataType(DataType.Password)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{6,}$", ErrorMessage = "Password must be at least 6 characters and contain at least 1 uppercase letter, 1 lowercase letter, 1 digit and 1 special character.")]
    public string Password { get; set; }
    [Required]
    [DataType(DataType.Password)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{6,}$", ErrorMessage = "Password must be at least 6 characters and contain at least 1 uppercase letter, 1 lowercase letter, 1 digit and 1 special character.")]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; }
    [Required]
    public int SubPlatformId { get; set; }
    public string ErrorMessage { get; set; }
}