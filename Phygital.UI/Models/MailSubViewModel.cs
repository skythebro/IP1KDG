using System.ComponentModel.DataAnnotations;

namespace Phygital.UI.Models;

public class MailSubViewModel
{
    public MailSubViewModel(string subject, string message, int subThemeId)
    {
        Subject = subject;
        Message = message;
        SubThemeId = subThemeId;
    }

    [Required]
    public string Subject { get; set; }
    [Required]
    public string Message { get; set; }
    [Required]
    public int SubThemeId { get; set; }
}