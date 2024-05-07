using Phygital.Domain.Util;

namespace Phygital.Domain.Platforms;

public class PlatformStyle
{
    public int Id { get; set; }
    public string BackgroundColor { get; set; }
    public string Font  { get; set; }
    
    public int SubPlatformId { get; set; }
    public SubPlatform SubPlatform { get; set; }
    
    public int MediaId { get; set; }
    public Media Logo { get; set; } //TODO: Force MediaType Image
    
    public PlatformStyle(int subPlatformId, string backgroundColor, string font, int mediaId)
    {
        SubPlatformId = subPlatformId;
        BackgroundColor = backgroundColor;
        Font = font;
        MediaId = mediaId;
    }
}