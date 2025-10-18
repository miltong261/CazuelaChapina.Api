using Microsoft.Extensions.Hosting;
using CazuelaChapina.Api.Models;

namespace CazuelaChapina.Api.Services
{
    public class EmailBackgroundService : BackgroundService
    {
        private readonly IEmailQueue _queue;
        private readonly IServiceScopeFactory _scopeFactory;

        public EmailBackgroundService(IEmailQueue queue, IServiceScopeFactory scopeFactory)
        {
            _queue = queue;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var message = await _queue.DequeueAsync(stoppingToken);
                if (message == null) continue;

                try {
                    using var scope = _scopeFactory.CreateScope();
                    var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                    if (emailService.IsConfigured)
                        await emailService.SendEmailAsync(message.To, message.Subject, message.Body);
                }
                catch (Exception ex) {
                    Console.WriteLine($"Error enviando email: {ex.Message}");
                }
            }
        }
    }
}
