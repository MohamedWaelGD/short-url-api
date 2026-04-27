namespace ShortUrl.Application.ShortUrls.Models;

public sealed record CreateShortUrlRequest(string OriginalUrl, DateTimeOffset? ExpiresAt, bool IsActive = true);
