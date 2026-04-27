using MediatR;
using ShortUrl.Application.Common.Models;

namespace ShortUrl.Application.ShortUrls.Commands.DeleteShortUrl;

public sealed record DeleteShortUrlCommand(string ShortCode) : IRequest<Result>;
