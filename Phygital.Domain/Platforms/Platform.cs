namespace Phygital.Domain.Platforms;

public class Platform
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    
    public int PlatformStyleId { get; set; }
    public PlatformStyle PlatformStyle { get; set; }
}