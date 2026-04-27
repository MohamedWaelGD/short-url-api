using MediatR;
using ShortUrl.Application.Common.Models;
using ShortUrl.Application.ShortUrls.Dtos;

namespace ShortUrl.Application.ShortUrls.Commands.CreateShortUrl;

public sealed record CreateShortUrlCommand(string OriginalUrl, DateTimeOffset? ExpiresAt, bool IsActive, string BaseUrl)
    : IRequest<Result<ShortUrlDto>>;
