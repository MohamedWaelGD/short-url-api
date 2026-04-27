using ShortUrl.Application.Common.Models;

namespace ShortUrl.Application.Abstractions;

public interface IShortUrlRepository : IGenericRepository<Domain.Entities.ShortUrl>
{
    Task<bool> ExistsByCodeAsync(string shortCode, CancellationToken cancellationToken = default);

    Task<Domain.Entities.ShortUrl?> GetByCodeAsync(string shortCode, CancellationToken cancellationToken = default);

    Task<Domain.Entities.ShortUrl?> GetByCodeAndUserIdAsync(string shortCode, Guid userId, CancellationToken cancellationToken = default);

    Task<PagedResult<Domain.Entities.ShortUrl>> GetByUserIdAsync(
        Guid userId,
        int pageNumber,
        int pageSize,
        string? search,
        bool? isActive,
        CancellationToken cancellationToken = default);
}
