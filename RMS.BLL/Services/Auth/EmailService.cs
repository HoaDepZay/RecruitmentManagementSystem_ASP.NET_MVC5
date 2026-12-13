using System.Threading.Tasks;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;

namespace RMS.BLL.Services
{
    public class EmailService : IEmailService
    {
        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var senderEmail = AppConfigHelper.Get("EmailSettings:SenderEmail", "noreply@nexustalent.local");
            var senderName = AppConfigHelper.Get("EmailSettings:SenderName", "NexusTalent");
            var smtpServer = AppConfigHelper.Get("EmailSettings:SmtpServer", "smtp.gmail.com");
            int port = int.TryParse(AppConfigHelper.Get("EmailSettings:Port", "587"), out var p) ? p : 587;
            var password = AppConfigHelper.Get("EmailSettings:Password", "");

            var email = new MimeMessage();
            email.Sender = MailboxAddress.Parse(senderEmail);
            email.Sender.Name = senderName;
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = body };
            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(smtpServer, port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(senderEmail, password);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}
