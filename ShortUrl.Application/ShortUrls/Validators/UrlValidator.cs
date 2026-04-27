using FluentValidation;

namespace ShortUrl.Application.ShortUrls.Validators;

internal static class UrlValidator
{
    public static IRuleBuilderOptions<T, string> MustBeHttpUrl<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty()
            .Must(value => Uri.TryCreate(value, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            .WithMessage("OriginalUrl must be an absolute URL starting with http:// or https://.");
    }
}
