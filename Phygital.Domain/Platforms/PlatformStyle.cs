using Phygital.Domain.Util;

namespace Phygital.Domain.Platforms;

public class PlatformStyle
{
    public int Id { get; set; }
    public string PrimaryColor { get; set; }
    public string SecondaryColor { get; set; }
    public string Font  { get; set; }
    
    public int SubPlatformId { get; set; }
    public SubPlatform SubPlatform { get; set; }
    
    public int MediaId { get; set; }
    public Media Logo { get; set; } //TODO: Force MediaType Image
    
    public PlatformStyle(int subPlatformId, string primaryColor, string secondaryColor, string font, int mediaId)
    {
        SubPlatformId = subPlatformId;
        PrimaryColor = primaryColor;
        SecondaryColor = secondaryColor;
        Font = font;
        MediaId = mediaId;
    }
    
    public PlatformStyle(int subPlatformId)
    {
        SubPlatformId = subPlatformId;
        PrimaryColor = "#BFD6FF";
        SecondaryColor = "#BFF6FF";
        Font = "Arial";
        MediaId = 0;
    }
}