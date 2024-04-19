using Microsoft.AspNetCore.Identity;

namespace Domain.Users;

public class Manager : IdentityUser
    
{
    public string _organisation { get; set; }

    public Manager(){}
}