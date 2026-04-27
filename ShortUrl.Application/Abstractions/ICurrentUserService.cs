namespace ShortUrl.Application.Abstractions;

public interface ICurrentUserService
{
    Guid? UserId { get; }
}
