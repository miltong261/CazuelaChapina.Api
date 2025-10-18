using CazuelaChapina.Api.Models;

namespace CazuelaChapina.Api.Services
{
    public interface IEmailQueue
    {
        ValueTask EnqueueAsync(EmailMessage message);
        ValueTask<EmailMessage?> DequeueAsync(CancellationToken cancellationToken);
    }
}
