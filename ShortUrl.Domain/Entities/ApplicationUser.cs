using Microsoft.AspNetCore.Identity;

namespace ShortUrl.Domain.Entities;

public sealed class ApplicationUser : IdentityUser<Guid>
{
}
