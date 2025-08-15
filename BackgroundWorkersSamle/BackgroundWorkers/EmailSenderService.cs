using BackgroundWorkersSamle.Data;
using BackgroundWorkersSamle.Services;
using Microsoft.EntityFrameworkCore;

namespace BackgroundWorkersSamle.BackgroundWorkers;

public class EmailSenderService(
    ILogger<EmailSenderService> logger,
    IServiceProvider serviceProvider)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Email Service запущено");

        while (!stoppingToken.IsCancellationRequested)
            try
            {
                var processedCount = await ProcessEmailQueue(stoppingToken);

                if (processedCount > 0) logger.LogInformation("Оброблено {Count} email'ів", processedCount);

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                logger.LogInformation("Email Service отримав сигнал зупинки");
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Помилка в Email Service");
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }

        logger.LogInformation("Email Service зупинено");
    }

    private async Task<int> ProcessEmailQueue(CancellationToken cancellationToken)
    {
        using var scope = serviceProvider.CreateScope();

        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var pendingEmails = await dbContext.EmailMessages
            .Where(e => e.Status == EmailStatus.Pending)
            .Take(10)
            .ToListAsync(cancellationToken);

        var processedCount = 0;

        foreach (var email in pendingEmails)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                await emailService.SendAsync(email.To, email.Subject, email.HtmlBody);

                email.Status = EmailStatus.Sent;
                email.SentAt = DateTime.UtcNow;

                processedCount++;
            }
            catch (Exception ex)
            {
                email.Status = EmailStatus.Failed;
                email.ErrorMessage = ex.Message;

                logger.LogError(ex, "Не вдалося відправити email {EmailId}", email.Id);
            }
        }

        if (pendingEmails.Any()) await dbContext.SaveChangesAsync(cancellationToken);

        return processedCount;
    }
}