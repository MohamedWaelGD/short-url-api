using MediatR;
using ShortUrl.Application.Common.Models;
using ShortUrl.Application.ShortUrls.Dtos;

namespace ShortUrl.Application.ShortUrls.Commands.RedirectShortUrl;

public sealed record RedirectShortUrlCommand(string ShortCode) : IRequest<Result<RedirectDto>>;
