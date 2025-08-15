using BackgroundWorkersSamle;
using BackgroundWorkersSamle.BackgroundWorkers;
using BackgroundWorkersSamle.Common;
using BackgroundWorkersSamle.Data;
using BackgroundWorkersSamle.Entities;
using BackgroundWorkersSamle.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// builder.Services.AddHostedService<SimpleWorker>();
builder.Services.AddHostedService<EmailSenderService>();

var configuration = builder.Configuration;
builder.Services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));

builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source = emails.db"));
builder.Services.AddScoped<IEmailService, EmailService>();


var app = builder.Build();

app.MapGet("/", () => "Hello World!");

// Ендпоінт для відправки email
app.MapPost("/send-email", async (HttpContext context, AppDbContext dbContext) =>
{
    try
    {
        // Отримуємо дані з тіла запиту
        var request = await context.Request.ReadFromJsonAsync<EmailRequest>();
        if (request == null) return Results.BadRequest("Invalid request data");

        // Створюємо нове повідомлення
        var emailMessage = new EmailMessage
        {
            To = request.To,
            Subject = request.Subject,
            HtmlBody = request.HtmlBody,
            TextBody = request.TextBody,
            From = request.From ?? "no-reply@example.com",
            FromName = request.FromName ?? "System",
            Status = EmailStatus.Pending,
            SentAt = DateTime.UtcNow
        };

        // Зберігаємо повідомлення в базі даних
        await dbContext.EmailMessages.AddAsync(emailMessage);
        await dbContext.SaveChangesAsync();

        return Results.Ok(new { Message = "Email queued successfully", EmailId = emailMessage.Id });
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

using (var scope = app.Services.CreateScope()) // Створюємо скоуп
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // Створюємо базу даних та таблиці, якщо їх немає
    await context.Database.EnsureCreatedAsync();
}

app.Run();