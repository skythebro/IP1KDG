using Domain.Themes;
using Microsoft.AspNetCore.Identity;

namespace Domain.Users;

public class Manager : IdentityUser
    
{
    public ICollection<Theme> Themes { get; set; }
    public Manager(){}
}