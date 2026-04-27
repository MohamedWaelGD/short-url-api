using FluentValidation;
using ShortUrl.Application.ShortUrls.Validators;

namespace ShortUrl.Application.ShortUrls.Commands.CreateShortUrl;

public sealed class CreateShortUrlCommandValidator : AbstractValidator<CreateShortUrlCommand>
{
    public CreateShortUrlCommandValidator()
    {
        RuleFor(command => command.OriginalUrl).MustBeHttpUrl();
    }
}
