using SendGrid;
using SendGrid.Helpers.Mail;

namespace Phygital.BL;

public class EmailSender: IEmailSender
{
    public async Task SendEmailAsync(string email, string subject, string message)
    {
        var apiKey = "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";
        var client = new SendGridClient(apiKey);
        var from = new EmailAddress("lendert.scheers@student.kdg.be", "Lendert");
        var to = new EmailAddress(email);
        var msg = MailHelper.CreateSingleEmail(from, to, subject, "", message);
        await client.SendEmailAsync(msg);
    }
    
    public async Task SendEmailToSubscribersAsync(IEnumerable<string> mails, string subject, string message)
    {
        var apiKey = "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";
        var client = new SendGridClient(apiKey);
        var from = new EmailAddress("lendert.scheers@student.kdg.be", "Lendert");

        var tasks = new List<Task>();

        foreach (var email in mails)
        {
            var to = new EmailAddress(email);
            var msg = MailHelper.CreateSingleEmail(from, to, subject, "", message);
            tasks.Add(client.SendEmailAsync(msg));
        }

        await Task.WhenAll(tasks);
    }


}