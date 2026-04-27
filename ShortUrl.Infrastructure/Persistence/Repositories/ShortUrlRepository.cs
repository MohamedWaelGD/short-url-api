using Microsoft.EntityFrameworkCore;
using ShortUrl.Application.Abstractions;
using ShortUrl.Application.Common.Models;

namespace ShortUrl.Infrastructure.Persistence.Repositories;

public sealed class ShortUrlRepository : GenericRepository<Domain.Entities.ShortUrl>, IShortUrlRepository
{
    public ShortUrlRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public Task<bool> ExistsByCodeAsync(string shortCode, CancellationToken cancellationToken = default)
    {
        return DbContext.ShortUrls.AnyAsync(shortUrl => shortUrl.ShortCode == shortCode, cancellationToken);
    }

    public Task<Domain.Entities.ShortUrl?> GetByCodeAsync(string shortCode, CancellationToken cancellationToken = default)
    {
        return DbContext.ShortUrls.FirstOrDefaultAsync(shortUrl => shortUrl.ShortCode == shortCode, cancellationToken);
    }

    public Task<Domain.Entities.ShortUrl?> GetByCodeAndUserIdAsync(string shortCode, Guid userId, CancellationToken cancellationToken = default)
    {
        return DbContext.ShortUrls.FirstOrDefaultAsync(
            shortUrl => shortUrl.ShortCode == shortCode && shortUrl.UserId == userId,
            cancellationToken);
    }

    public async Task<PagedResult<Domain.Entities.ShortUrl>> GetByUserIdAsync(
        Guid userId,
        int pageNumber,
        int pageSize,
        string? search,
        bool? isActive,
        CancellationToken cancellationToken = default)
    {
        var query = DbContext.ShortUrls.AsNoTracking().Where(shortUrl => shortUrl.UserId == userId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim().ToLowerInvariant();
            query = query.Where(shortUrl => shortUrl.OriginalUrl.ToLower().Contains(normalizedSearch) || shortUrl.ShortCode.Contains(normalizedSearch));
        }

        if (isActive.HasValue)
        {
            query = query.Where(shortUrl => shortUrl.IsActive == isActive.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(shortUrl => shortUrl.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Domain.Entities.ShortUrl>(items, pageNumber, pageSize, totalCount);
    }
}
