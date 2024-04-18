using System.Net;
using System.Net.Mail;

namespace BL;

public class EmailSender: IEmailSender
{
    public async Task SendEmailAsync(string email, string subject, string message)
    {
        string smtpServer = "smtp.sendgrid.net";
        int smtpPort = 587;
        string apiKey = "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";
    
        MailMessage mail = new MailMessage();
        mail.From = new MailAddress("lendert.scheers@student.kdg.be");
        mail.To.Add(email);
        mail.Subject = subject;
        mail.Body = message;
    
        using (SmtpClient smtpClient = new SmtpClient(smtpServer, smtpPort))
        {
            smtpClient.UseDefaultCredentials = false;
            smtpClient.Credentials = new NetworkCredential("apikey", apiKey);
            smtpClient.EnableSsl = true;
        
            smtpClient.Send(mail);
        }
    }

}