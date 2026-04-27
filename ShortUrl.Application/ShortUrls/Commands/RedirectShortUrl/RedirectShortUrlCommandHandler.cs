using MediatR;
using ShortUrl.Application.Abstractions;
using ShortUrl.Application.Common;
using ShortUrl.Application.Common.Models;
using ShortUrl.Application.ShortUrls.Dtos;

namespace ShortUrl.Application.ShortUrls.Commands.RedirectShortUrl;

public sealed class RedirectShortUrlCommandHandler : IRequestHandler<RedirectShortUrlCommand, Result<RedirectDto>>
{
    private readonly IShortUrlRepository _shortUrlRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public RedirectShortUrlCommandHandler(IShortUrlRepository shortUrlRepository, IUnitOfWork unitOfWork, IDateTimeProvider dateTimeProvider)
    {
        _shortUrlRepository = shortUrlRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<Result<RedirectDto>> Handle(RedirectShortUrlCommand request, CancellationToken cancellationToken)
    {
        var shortCode = request.ShortCode.ToLowerInvariant();
        var entity = await _shortUrlRepository.GetByCodeAsync(shortCode, cancellationToken);

        if (entity is null)
        {
            return Result<RedirectDto>.Failure(Errors.ShortUrl.NotFound);
        }

        if (!entity.IsActive)
        {
            return Result<RedirectDto>.Failure(Errors.ShortUrl.Inactive);
        }

        if (entity.IsExpired(_dateTimeProvider.UtcNow))
        {
            return Result<RedirectDto>.Failure(Errors.ShortUrl.Expired);
        }

        entity.IncreaseAccessCount();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<RedirectDto>.Success(new RedirectDto(entity.OriginalUrl));
    }
}
