using BackgroundWorkersSamle.Entities;

namespace BackgroundWorkersSamle.Services;

internal interface IEmailService
{
    Task<bool> SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default);
    Task<string> SendAsync(EmailMessage emailMessage, CancellationToken cancellationToken = default);
}