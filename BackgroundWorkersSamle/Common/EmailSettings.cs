namespace BackgroundWorkersSamle.Common;

/// <summary>
///     Налаштування для email нотифікацій
/// </summary>
public sealed class EmailSettings
{
    /// <summary>
    ///     Назва секції в конфігурації
    /// </summary>
    public const string SectionName = "Email";

    /// <summary>
    ///     SMTP сервер
    /// </summary>
    public string SmtpServer { get; set; } = string.Empty;

    /// <summary>
    ///     Порт SMTP сервера
    /// </summary>
    public int SmtpPort { get; set; } = 587;

    /// <summary>
    ///     Використовувати SSL
    /// </summary>
    public bool UseSsl { get; set; } = true;

    /// <summary>
    ///     Ім'я користувача для аутентифікації
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    ///     Пароль для аутентифікації
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    ///     Email відправника за замовчуванням
    /// </summary>
    public string DefaultFromEmail { get; set; } = string.Empty;

    /// <summary>
    ///     Ім'я відправника за замовчуванням
    /// </summary>
    public string DefaultFromName { get; set; } = string.Empty;

    /// <summary>
    ///     Таймаут для відправлення (в секундах)
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    ///     Максимальна кількість спроб відправлення
    /// </summary>
    public int MaxRetryAttempts { get; set; } = 3;

    /// <summary>
    ///     Увімкнено чи ні
    /// </summary>
    public bool Enabled { get; set; } = true;
}