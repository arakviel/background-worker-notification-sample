using BackgroundWorkersSamle.Common;
using BackgroundWorkersSamle.Entities;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace BackgroundWorkersSamle.Services;

public sealed class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly EmailSettings _settings;

    public EmailService(ILogger<EmailService> logger, IOptions<EmailSettings> settings)
    {
        _logger = logger;
        _settings = settings.Value;
    }

    public async Task<bool> SendAsync(string to, string subject, string body,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var messageId = await SendAsync(new EmailMessage
            {
                To = to,
                Subject = subject,
                HtmlBody = body
            }, cancellationToken);

            return !string.IsNullOrEmpty(messageId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Виняток при відправленні email до {To}", to);
            return false;
        }
    }

    public async Task<string> SendAsync(EmailMessage emailMessage, CancellationToken cancellationToken = default)
    {
        if (!_settings.Enabled)
        {
            _logger.LogInformation("Email відправлення вимкнено в конфігурації");
            return $"disabled_{Guid.NewGuid():N}";
        }

        try
        {
            _logger.LogInformation("Відправлення email до {To} з темою '{Subject}'", emailMessage.To,
                emailMessage.Subject);

            var message = new MimeMessage();

            // Налаштування відправника
            var fromEmail = emailMessage.From ?? _settings.DefaultFromEmail;
            var fromName = emailMessage.FromName ?? _settings.DefaultFromName;
            message.From.Add(new MailboxAddress(fromName, fromEmail));

            // Налаштування одержувача
            message.To.Add(new MailboxAddress("", emailMessage.To));

            // Тема
            message.Subject = emailMessage.Subject;

            // Тіло повідомлення
            var bodyBuilder = new BodyBuilder();
            if (!string.IsNullOrEmpty(emailMessage.HtmlBody)) bodyBuilder.HtmlBody = emailMessage.HtmlBody;
            if (!string.IsNullOrEmpty(emailMessage.TextBody)) bodyBuilder.TextBody = emailMessage.TextBody;
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();

            // Підключення до SMTP сервера
            var secureSocketOptions = _settings.UseSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None;
            await client.ConnectAsync(_settings.SmtpServer, _settings.SmtpPort, secureSocketOptions, cancellationToken);

            // Аутентифікація
            if (!string.IsNullOrEmpty(_settings.Username) && !string.IsNullOrEmpty(_settings.Password))
                await client.AuthenticateAsync(_settings.Username, _settings.Password, cancellationToken);

            // Відправлення
            var messageId = await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);

            _logger.LogInformation("Email успішно відправлено до {To} з ID {MessageId}", emailMessage.To, messageId);
            return messageId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Виняток при відправленні email до {To}", emailMessage.To);
            throw;
        }
    }
}