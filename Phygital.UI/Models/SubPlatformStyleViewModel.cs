using System.ComponentModel.DataAnnotations;

namespace Phygital.UI.Models;

public class SubPlatformStyleViewModel
{
    public string PrimaryColor { get; set; }
    public string SecondaryColor { get; set; }
    public string Font { get; set; }
    public IFormFile Image { get; set; }
    public string ImageBase64 { get; set; }
    [Required]
    public int SubPlatformId { get; set; }
}