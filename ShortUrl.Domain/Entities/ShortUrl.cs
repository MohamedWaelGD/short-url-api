namespace ShortUrl.Domain.Entities;

public sealed class ShortUrl
{
    private ShortUrl()
    {
        OriginalUrl = string.Empty;
        ShortCode = string.Empty;
    }

    private ShortUrl(Guid id, Guid userId, string originalUrl, string shortCode, DateTimeOffset? expiresAt, bool isActive, DateTimeOffset createdAt)
    {
        Id = id;
        UserId = userId;
        OriginalUrl = originalUrl;
        ShortCode = shortCode.ToLowerInvariant();
        ExpiresAt = expiresAt;
        IsActive = isActive;
        CreatedAt = createdAt;
        AccessCount = 0;
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string OriginalUrl { get; private set; }
    public string ShortCode { get; private set; }
    public long AccessCount { get; private set; }
    public DateTimeOffset? ExpiresAt { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    public static ShortUrl Create(Guid userId, string originalUrl, string shortCode, DateTimeOffset? expiresAt, bool isActive, DateTimeOffset createdAt)
    {
        return new ShortUrl(Guid.NewGuid(), userId, originalUrl, shortCode, expiresAt, isActive, createdAt);
    }

    public bool IsExpired(DateTimeOffset now) => ExpiresAt.HasValue && ExpiresAt.Value <= now;

    public void IncreaseAccessCount() => AccessCount++;

    public void Update(string originalUrl, DateTimeOffset? expiresAt, bool isActive, DateTimeOffset now)
    {
        OriginalUrl = originalUrl;
        ExpiresAt = expiresAt;
        IsActive = isActive;
        UpdatedAt = now;
    }
}
