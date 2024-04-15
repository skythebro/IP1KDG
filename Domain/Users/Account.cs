using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Domain.Users;

public class Account: IdentityUser
{
    [Required]
    public string _userName { get; set; }
    [Required]
    public string _password { get; set; }
    [Required]
    public string _email { get; set; }
    public bool _verified { get; set; }
    public string Role { get; set; }

    public Account(string userName, string password, string email, bool verified, string role)
    {
        _userName = userName;
        _password = password;
        _email = email;
        _verified = verified;
        Role = role;
    }

    public Account()
    {
        
    }
}