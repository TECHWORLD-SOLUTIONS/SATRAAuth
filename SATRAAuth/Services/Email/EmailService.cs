using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace SATRAAuth.Services.Email
{

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;
        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;

        }

        public async Task SendAsync(string to, string subject, string body, string? htmlBody = null)
        {
            var s = _config.GetSection("Smtp");
            var password = s["Password"];
            if (string.IsNullOrWhiteSpace(password))
            {
                _logger.LogWarning("[DEV - SMTP not configured] Email to {To} | {Subject} | {Body}", to, subject, body);
                return;
            }

            var msg = new MimeMessage();
            msg.From.Add(new MailboxAddress("SATRA Auth", s["From"]!));
            msg.To.Add(MailboxAddress.Parse(to));
            msg.Subject = subject;

            var builder = new BodyBuilder { TextBody = body, HtmlBody = htmlBody };
            msg.Body = builder.ToMessageBody();
            using var client = new SmtpClient();
            await client.ConnectAsync(s["Host"], int.Parse(s["Port"]!), SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(s["User"], password);
            await client.SendAsync(msg);
            await client.DisconnectAsync(true);
        }
    }
}