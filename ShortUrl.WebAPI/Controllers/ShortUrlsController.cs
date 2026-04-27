using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShortUrl.Application.ShortUrls.Commands.CreateShortUrl;
using ShortUrl.Application.ShortUrls.Commands.DeleteShortUrl;
using ShortUrl.Application.ShortUrls.Commands.RedirectShortUrl;
using ShortUrl.Application.ShortUrls.Commands.UpdateShortUrl;
using ShortUrl.Application.ShortUrls.Dtos;
using ShortUrl.Application.ShortUrls.Models;
using ShortUrl.Application.ShortUrls.Queries.GetShortUrlByCode;
using ShortUrl.Application.ShortUrls.Queries.GetShortUrls;
using ShortUrl.Application.Common.Models;
using ShortUrl.WebAPI.Extensions;

namespace ShortUrl.WebAPI.Controllers;

[ApiController]
public sealed class ShortUrlsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ShortUrlsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Authorize]
    [HttpPost("api/short-urls")]
    [ProducesResponseType(typeof(ShortUrlDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateShortUrlRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CreateShortUrlCommand(
            request.OriginalUrl,
            request.ExpiresAt,
            request.IsActive,
            GetBaseUrl()), cancellationToken);

        return result.ToCreatedActionResult(nameof(GetByCode), new { shortCode = result.Value?.ShortCode });
    }

    [Authorize]
    [HttpPut("api/short-urls/{shortCode}")]
    [ProducesResponseType(typeof(ShortUrlDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(string shortCode, [FromBody] UpdateShortUrlRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new UpdateShortUrlCommand(
            shortCode,
            request.OriginalUrl,
            request.ExpiresAt,
            request.IsActive,
            GetBaseUrl()), cancellationToken);

        return result.ToActionResult();
    }

    [Authorize]
    [HttpGet("api/short-urls/{shortCode}", Name = nameof(GetByCode))]
    [ProducesResponseType(typeof(ShortUrlDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByCode(string shortCode, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetShortUrlByCodeQuery(shortCode, GetBaseUrl()), cancellationToken);
        return result.ToActionResult();
    }

    [Authorize]
    [HttpGet("api/short-urls")]
    [ProducesResponseType(typeof(PagedResult<ShortUrlDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null, [FromQuery] bool? isActive = null, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetShortUrlsQuery(pageNumber, pageSize, search, isActive, GetBaseUrl()), cancellationToken);
        return result.ToActionResult();
    }

    [Authorize]
    [HttpDelete("api/short-urls/{shortCode}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string shortCode, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeleteShortUrlCommand(shortCode), cancellationToken);
        return result.ToActionResult();
    }

    [AllowAnonymous]
    [HttpGet("api/{shortCode:regex(^[[a-zA-Z0-9]]{{6,8}}$)}")]
    [ProducesResponseType(StatusCodes.Status302Found)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status410Gone)]
    public async Task<IActionResult> RedirectToOriginalUrl(string shortCode, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new RedirectShortUrlCommand(shortCode), cancellationToken);
        return result.IsSuccess ? Redirect(result.Value!.OriginalUrl) : ResultExtensions.ToProblem(result.Error);
    }

    private string GetBaseUrl() => $"{Request.Scheme}://{Request.Host}";
}
