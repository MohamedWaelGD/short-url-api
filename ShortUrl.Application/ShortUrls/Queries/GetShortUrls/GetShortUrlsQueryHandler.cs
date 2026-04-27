using MediatR;
using ShortUrl.Application.Abstractions;
using ShortUrl.Application.Common;
using ShortUrl.Application.Common.Models;
using ShortUrl.Application.ShortUrls.Dtos;

namespace ShortUrl.Application.ShortUrls.Queries.GetShortUrls;

public sealed class GetShortUrlsQueryHandler : IRequestHandler<GetShortUrlsQuery, Result<PagedResult<ShortUrlDto>>>
{
    private readonly IShortUrlRepository _shortUrlRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetShortUrlsQueryHandler(IShortUrlRepository shortUrlRepository, ICurrentUserService currentUserService)
    {
        _shortUrlRepository = shortUrlRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<PagedResult<ShortUrlDto>>> Handle(GetShortUrlsQuery request, CancellationToken cancellationToken)
    {
        if (_currentUserService.UserId is not { } userId)
        {
            return Result<PagedResult<ShortUrlDto>>.Failure(Errors.NotAuthenticated);
        }

        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var page = await _shortUrlRepository.GetByUserIdAsync(userId, pageNumber, pageSize, request.Search, request.IsActive, cancellationToken);
        var items = page.Items.Select(entity => entity.ToDto(request.BaseUrl)).ToList();

        return Result<PagedResult<ShortUrlDto>>.Success(new PagedResult<ShortUrlDto>(items, page.PageNumber, page.PageSize, page.TotalCount));
    }
}
