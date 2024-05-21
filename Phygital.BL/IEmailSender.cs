namespace Phygital.BL;

public interface IEmailSender
{
    Task SendEmailAsync(string email, string subject, string message);
    Task SendEmailToSubscribersAsync(IEnumerable<string> email, string subject, string message);
    
}