using MediatR;
using ShortUrl.Application.Common.Models;
using ShortUrl.Application.ShortUrls.Dtos;

namespace ShortUrl.Application.ShortUrls.Queries.GetShortUrlByCode;

public sealed record GetShortUrlByCodeQuery(string ShortCode, string BaseUrl) : IRequest<Result<ShortUrlDto>>;
