using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ShortUrl.Infrastructure.Persistence.Configurations;

public sealed class ShortUrlConfiguration : IEntityTypeConfiguration<Domain.Entities.ShortUrl>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.ShortUrl> builder)
    {
        builder.ToTable("short_urls");

        builder.HasKey(shortUrl => shortUrl.Id);

        builder.Property(shortUrl => shortUrl.Id).HasColumnName("id");
        builder.Property(shortUrl => shortUrl.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(shortUrl => shortUrl.OriginalUrl).HasColumnName("original_url").IsRequired();
        builder.Property(shortUrl => shortUrl.ShortCode).HasColumnName("short_code").HasMaxLength(20).IsRequired();
        builder.Property(shortUrl => shortUrl.AccessCount).HasColumnName("access_count").HasDefaultValue(0L).IsRequired();
        builder.Property(shortUrl => shortUrl.ExpiresAt).HasColumnName("expires_at");
        builder.Property(shortUrl => shortUrl.IsActive).HasColumnName("is_active").HasDefaultValue(true).IsRequired();
        builder.Property(shortUrl => shortUrl.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(shortUrl => shortUrl.UpdatedAt).HasColumnName("updated_at");

        builder.HasIndex(shortUrl => shortUrl.ShortCode).IsUnique();
        builder.HasIndex(shortUrl => shortUrl.UserId);
    }
}
