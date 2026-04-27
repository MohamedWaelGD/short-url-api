using MediatR;
using ShortUrl.Application.Abstractions;
using ShortUrl.Application.Common;
using ShortUrl.Application.Common.Models;
using ShortUrl.Application.ShortUrls.Dtos;

namespace ShortUrl.Application.ShortUrls.Queries.GetShortUrlByCode;

public sealed class GetShortUrlByCodeQueryHandler : IRequestHandler<GetShortUrlByCodeQuery, Result<ShortUrlDto>>
{
    private readonly IShortUrlRepository _shortUrlRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetShortUrlByCodeQueryHandler(IShortUrlRepository shortUrlRepository, ICurrentUserService currentUserService)
    {
        _shortUrlRepository = shortUrlRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ShortUrlDto>> Handle(GetShortUrlByCodeQuery request, CancellationToken cancellationToken)
    {
        if (_currentUserService.UserId is not { } userId)
        {
            return Result<ShortUrlDto>.Failure(Errors.NotAuthenticated);
        }

        var shortCode = request.ShortCode.ToLowerInvariant();
        var entity = await _shortUrlRepository.GetByCodeAndUserIdAsync(shortCode, userId, cancellationToken);

        return entity is null
            ? Result<ShortUrlDto>.Failure(Errors.ShortUrl.NotFound)
            : Result<ShortUrlDto>.Success(entity.ToDto(request.BaseUrl));
    }
}
