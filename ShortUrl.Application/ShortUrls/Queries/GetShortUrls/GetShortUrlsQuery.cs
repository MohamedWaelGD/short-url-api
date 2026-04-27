using MediatR;
using ShortUrl.Application.Common.Models;
using ShortUrl.Application.ShortUrls.Dtos;

namespace ShortUrl.Application.ShortUrls.Queries.GetShortUrls;

public sealed record GetShortUrlsQuery(int PageNumber, int PageSize, string? Search, bool? IsActive, string BaseUrl)
    : IRequest<Result<PagedResult<ShortUrlDto>>>;
