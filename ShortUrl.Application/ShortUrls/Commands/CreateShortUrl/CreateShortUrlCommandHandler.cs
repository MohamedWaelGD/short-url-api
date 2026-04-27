using MediatR;
using ShortUrl.Application.Abstractions;
using ShortUrl.Application.Common;
using ShortUrl.Application.Common.Models;
using ShortUrl.Application.ShortUrls.Dtos;

namespace ShortUrl.Application.ShortUrls.Commands.CreateShortUrl;

public sealed class CreateShortUrlCommandHandler : IRequestHandler<CreateShortUrlCommand, Result<ShortUrlDto>>
{
    private const int MaxGenerationAttempts = 10;
    private readonly IShortUrlRepository _shortUrlRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IShortCodeGenerator _shortCodeGenerator;

    public CreateShortUrlCommandHandler(
        IShortUrlRepository shortUrlRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider,
        IShortCodeGenerator shortCodeGenerator)
    {
        _shortUrlRepository = shortUrlRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
        _shortCodeGenerator = shortCodeGenerator;
    }

    public async Task<Result<ShortUrlDto>> Handle(CreateShortUrlCommand request, CancellationToken cancellationToken)
    {
        if (_currentUserService.UserId is not { } userId)
        {
            return Result<ShortUrlDto>.Failure(Errors.NotAuthenticated);
        }

        for (var attempt = 0; attempt < MaxGenerationAttempts; attempt++)
        {
            var shortCode = _shortCodeGenerator.Generate().ToLowerInvariant();
            var exists = await _shortUrlRepository.ExistsByCodeAsync(shortCode, cancellationToken);
            if (exists)
            {
                continue;
            }

            var entity = Domain.Entities.ShortUrl.Create(
                userId,
                request.OriginalUrl,
                shortCode,
                request.ExpiresAt,
                request.IsActive,
                _dateTimeProvider.UtcNow);

            await _shortUrlRepository.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<ShortUrlDto>.Success(entity.ToDto(request.BaseUrl));
        }

        return Result<ShortUrlDto>.Failure(Errors.ShortUrl.CodeAlreadyExists);
    }
}
