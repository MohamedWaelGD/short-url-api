using MediatR;
using ShortUrl.Application.Abstractions;
using ShortUrl.Application.Common;
using ShortUrl.Application.Common.Models;
using ShortUrl.Application.ShortUrls.Dtos;

namespace ShortUrl.Application.ShortUrls.Commands.UpdateShortUrl;

public sealed class UpdateShortUrlCommandHandler : IRequestHandler<UpdateShortUrlCommand, Result<ShortUrlDto>>
{
    private readonly IShortUrlRepository _shortUrlRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public UpdateShortUrlCommandHandler(IShortUrlRepository shortUrlRepository, IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IDateTimeProvider dateTimeProvider)
    {
        _shortUrlRepository = shortUrlRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<Result<ShortUrlDto>> Handle(UpdateShortUrlCommand request, CancellationToken cancellationToken)
    {
        if (_currentUserService.UserId is not { } userId)
        {
            return Result<ShortUrlDto>.Failure(Errors.NotAuthenticated);
        }

        var shortCode = request.ShortCode.ToLowerInvariant();
        var entity = await _shortUrlRepository.GetByCodeAndUserIdAsync(shortCode, userId, cancellationToken);

        if (entity is null)
        {
            return Result<ShortUrlDto>.Failure(Errors.ShortUrl.NotFound);
        }

        entity.Update(request.OriginalUrl, request.ExpiresAt, request.IsActive, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<ShortUrlDto>.Success(entity.ToDto(request.BaseUrl));
    }
}
