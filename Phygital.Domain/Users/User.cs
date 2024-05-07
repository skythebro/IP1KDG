using Microsoft.AspNetCore.Identity;
using Phygital.Domain.Platforms;

namespace Phygital.Domain.Users;

public class User : IdentityUser
{
    public int SubPlatformId { get; set; }
    public SubPlatform SubPlatform { get; set; }
    public User(){}
}