namespace Phygital.Domain.Platforms;

public class PlatformStyle
{
    public int Id { get; set; }
    private Media _logo; //TODO: Force MediaType Image
    private string _backgroundColor;
    private string _font;
    
    public int SubPlatformId { get; set; }
    public SubPlatform SubPlatform { get; set; }
}