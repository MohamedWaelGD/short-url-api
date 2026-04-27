using MediatR;
using ShortUrl.Application.Abstractions;
using ShortUrl.Application.Common;
using ShortUrl.Application.Common.Models;

namespace ShortUrl.Application.ShortUrls.Commands.DeleteShortUrl;

public sealed class DeleteShortUrlCommandHandler : IRequestHandler<DeleteShortUrlCommand, Result>
{
    private readonly IShortUrlRepository _shortUrlRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public DeleteShortUrlCommandHandler(IShortUrlRepository shortUrlRepository, IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _shortUrlRepository = shortUrlRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(DeleteShortUrlCommand request, CancellationToken cancellationToken)
    {
        if (_currentUserService.UserId is not { } userId)
        {
            return Result.Failure(Errors.NotAuthenticated);
        }

        var shortCode = request.ShortCode.ToLowerInvariant();
        var entity = await _shortUrlRepository.GetByCodeAndUserIdAsync(shortCode, userId, cancellationToken);

        if (entity is null)
        {
            return Result.Failure(Errors.ShortUrl.NotFound);
        }

        _shortUrlRepository.Remove(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
