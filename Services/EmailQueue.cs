using System.Threading.Channels;
using CazuelaChapina.Api.Models;

namespace CazuelaChapina.Api.Services
{
    public class EmailQueue : IEmailQueue
    {
        private readonly Channel<EmailMessage> _channel = Channel.CreateUnbounded<EmailMessage>();

        public async ValueTask EnqueueAsync(EmailMessage message)
        {
            await _channel.Writer.WriteAsync(message);
        }

        public async ValueTask<EmailMessage?> DequeueAsync(CancellationToken cancellationToken)
        {
            return await _channel.Reader.ReadAsync(cancellationToken);
        }
    }
}
