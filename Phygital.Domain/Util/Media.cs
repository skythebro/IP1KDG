namespace Phygital.Domain.Util;

public class Media
{
    public int Id { get; set; }
    public MediaType Type { get; set; }
    public string Source { get; set; }
    
    public Media()
    {
        Type = MediaType.Image;
        Source = "/clientapp/src/images/default.png";
    }
}