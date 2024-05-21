using System.ComponentModel.DataAnnotations;

namespace Phygital.UI.Models;

public class MailSubViewModel
{
    [Required]
    public string Subject { get; set; }
    [Required]
    public string Message { get; set; }
    [Required]
    public int SubThemeId { get; set; }
}