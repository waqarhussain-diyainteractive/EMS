using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Infrastructure.Settings;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly MailKitSettings _mailKitSettings;

        public EmailService(IOptions<MailKitSettings> mailKitSettings)
        {
            _mailKitSettings = mailKitSettings.Value;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(_mailKitSettings.SenderName, _mailKitSettings.SenderEmail));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;
            email.Body = new TextPart(TextFormat.Html) { Text = body };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_mailKitSettings.SmtpServer, _mailKitSettings.Port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_mailKitSettings.SenderEmail, _mailKitSettings.Password);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}
