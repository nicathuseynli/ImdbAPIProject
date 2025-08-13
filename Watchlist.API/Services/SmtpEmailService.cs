using System.Net;
using System.Net.Mail;

namespace Watchlist.API.Services
{
    public interface IEmailService
    {
        Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken ct = default);
    }

    public sealed class SmtpEmailService : IEmailService
    {
        private readonly IConfiguration _cfg;
        public SmtpEmailService(IConfiguration cfg) => _cfg = cfg;

        public async Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken ct = default)
        {
            var host = _cfg["Email:SmtpHost"];
            var port = int.Parse(_cfg["Email:SmtpPort"] ?? "587");
            var enableSsl = bool.Parse(_cfg["Email:EnableSsl"] ?? "true");
            var from = _cfg["Email:From"] ?? "noreply@example.com";
            var fromName = _cfg["Email:FromName"] ?? "Watchlist Bot";
            var user = _cfg["Email:Username"];
            var pass = _cfg["Email:Password"];
            var fallback = bool.Parse(_cfg["Email:FallbackToConsole"] ?? "true");

            try
            {
                using var client = new SmtpClient(host!, port) { EnableSsl = enableSsl };
                if (!string.IsNullOrWhiteSpace(user))
                    client.Credentials = new NetworkCredential(user, pass);

                using var msg = new MailMessage(new MailAddress(from, fromName), new MailAddress(toEmail))
                {
                    Subject = subject,
                    Body = htmlBody,
                    IsBodyHtml = true
                };

                await client.SendMailAsync(msg, ct);
            }
            catch when (fallback)
            {
                Console.WriteLine($"\n[EMAIL FALLBACK]\nTO: {toEmail}\nSUBJECT: {subject}\nBODY:\n{htmlBody}\n");
            }
        }
    }
}

