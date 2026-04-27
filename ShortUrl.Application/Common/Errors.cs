using ShortUrl.Application.Common.Models;

namespace ShortUrl.Application.Common;

public static class Errors
{
    public static readonly Error NotAuthenticated = new("Auth.NotAuthenticated", "The current request is not authenticated.", ErrorType.Unauthorized);

    public static class ShortUrl
    {
        public static readonly Error NotFound = new("ShortUrl.NotFound", "The short URL was not found.", ErrorType.NotFound);
        public static readonly Error Expired = new("ShortUrl.Expired", "The short URL has expired.", ErrorType.Gone);
        public static readonly Error Inactive = new("ShortUrl.Inactive", "The short URL is inactive.", ErrorType.NotFound);
        public static readonly Error CodeAlreadyExists = new("ShortUrl.CodeAlreadyExists", "The generated short code already exists.", ErrorType.Conflict);
    }
}
