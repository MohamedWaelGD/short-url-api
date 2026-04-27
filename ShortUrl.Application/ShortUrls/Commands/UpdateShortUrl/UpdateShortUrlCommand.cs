using MediatR;
using ShortUrl.Application.Common.Models;
using ShortUrl.Application.ShortUrls.Dtos;

namespace ShortUrl.Application.ShortUrls.Commands.UpdateShortUrl;

public sealed record UpdateShortUrlCommand(string ShortCode, string OriginalUrl, DateTimeOffset? ExpiresAt, bool IsActive, string BaseUrl)
    : IRequest<Result<ShortUrlDto>>;
