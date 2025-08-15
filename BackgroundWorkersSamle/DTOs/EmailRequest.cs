public record EmailRequest(
    string To,
    string Subject,
    string HtmlBody,
    string? TextBody,
    string? From,
    string? FromName);