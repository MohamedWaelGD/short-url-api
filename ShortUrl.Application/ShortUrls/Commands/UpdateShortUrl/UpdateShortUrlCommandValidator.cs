using FluentValidation;
using ShortUrl.Application.ShortUrls.Validators;

namespace ShortUrl.Application.ShortUrls.Commands.UpdateShortUrl;

public sealed class UpdateShortUrlCommandValidator : AbstractValidator<UpdateShortUrlCommand>
{
    public UpdateShortUrlCommandValidator()
    {
        RuleFor(command => command.ShortCode).NotEmpty();
        RuleFor(command => command.OriginalUrl).MustBeHttpUrl();
    }
}
