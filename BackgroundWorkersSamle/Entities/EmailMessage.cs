namespace BackgroundWorkersSamle.Entities;

/// <summary>
///     Повідомлення електронної пошти
/// </summary>
public class EmailMessage
{
    public EmailMessage()
    {
        Id = Guid.NewGuid();
    }

    public Guid Id { get; set; }

    /// <summary>
    ///     Адреса одержувача
    /// </summary>
    public string To { get; set; } = string.Empty;

    /// <summary>
    ///     Тема повідомлення
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    ///     HTML тіло повідомлення
    /// </summary>
    public string HtmlBody { get; set; } = string.Empty;

    /// <summary>
    ///     Текстове тіло повідомлення
    /// </summary>
    public string? TextBody { get; set; }

    /// <summary>
    ///     Адреса відправника
    /// </summary>
    public string? From { get; set; }

    /// <summary>
    ///     Ім'я відправника
    /// </summary>
    public string? FromName { get; set; }

    public EmailStatus Status { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime? SentAt { get; set; }
}