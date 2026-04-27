namespace ShortUrl.Application.ShortUrls.Dtos;

public sealed record ShortUrlDto(
    Guid Id,
    string OriginalUrl,
    string ShortCode,
    string ShortUrl,
    long AccessCount,
    DateTimeOffset? ExpiresAt,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);
