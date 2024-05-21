using Phygital.Domain.Themes;
using Phygital.Domain.Users;

namespace Phygital.Domain.Platforms;

public class SubPlatform
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    
    public ICollection<User> Users { get; set; }
    public ICollection<Theme> Themes { get; set; }
    public ICollection<PlatformStyle> PlatformStyle { get; set; }
    
    public SubPlatform(string name, string description)
    {
        Name = name;
        Description = description;
        Users = new List<User>();
    }
}