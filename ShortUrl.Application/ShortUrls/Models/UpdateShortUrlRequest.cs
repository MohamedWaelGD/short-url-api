namespace ShortUrl.Application.ShortUrls.Models;

public sealed record UpdateShortUrlRequest(string OriginalUrl, DateTimeOffset? ExpiresAt, bool IsActive = true);
