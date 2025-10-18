using System.Net;
using System.Net.Mail;

namespace CazuelaChapina.Api.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
        bool IsConfigured { get; }
    }

    public class EmailService : IEmailService
    {
        private readonly string? _host;
        private readonly int? _port;
        private readonly string? _user;
        private readonly string? _pass;
        private readonly string? _from;

        public bool IsConfigured { get; }

        public EmailService()
        {
            _host = Environment.GetEnvironmentVariable("Smtp__Host");
            _port = int.TryParse(Environment.GetEnvironmentVariable("Smtp__Port"), out var p) ? p : null;
            _user = Environment.GetEnvironmentVariable("Smtp__User");
            _pass = Environment.GetEnvironmentVariable("Smtp__Pass");
            _from = Environment.GetEnvironmentVariable("Smtp__From");

            IsConfigured = !string.IsNullOrEmpty(_host)
                && !string.IsNullOrEmpty(_user)
                && !string.IsNullOrEmpty(_pass)
                && !string.IsNullOrEmpty(_from);
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            if (!IsConfigured)
                return;

            using var client = new SmtpClient(_host, _port ?? 587)
            {
                Credentials = new NetworkCredential(_user, _pass),
                EnableSsl = true
            };

            var mail = new MailMessage(_from, to, subject, body)
            {
                IsBodyHtml = true
            };

            await client.SendMailAsync(mail);
        }
    }
}
