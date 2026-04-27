using ShortUrl.Application.ShortUrls.Dtos;

namespace ShortUrl.Application.ShortUrls;

internal static class ShortUrlMapping
{
    public static ShortUrlDto ToDto(this Domain.Entities.ShortUrl shortUrl, string baseUrl)
    {
        return new ShortUrlDto(
            shortUrl.Id,
            shortUrl.OriginalUrl,
            shortUrl.ShortCode,
            $"{baseUrl.TrimEnd('/')}/{shortUrl.ShortCode}",
            shortUrl.AccessCount,
            shortUrl.ExpiresAt,
            shortUrl.IsActive,
            shortUrl.CreatedAt,
            shortUrl.UpdatedAt);
    }
}
