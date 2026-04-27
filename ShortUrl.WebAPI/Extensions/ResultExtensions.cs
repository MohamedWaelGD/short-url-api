using Microsoft.AspNetCore.Mvc;
using ShortUrl.Application.Common.Models;

namespace ShortUrl.WebAPI.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult(this Result result)
    {
        return result.IsSuccess ? new NoContentResult() : ToProblem(result.Error);
    }

    public static IActionResult ToActionResult<T>(this Result<T> result)
    {
        return result.IsSuccess ? new OkObjectResult(result.Value) : ToProblem(result.Error);
    }

    public static IActionResult ToCreatedActionResult<T>(this Result<T> result, string actionName, object routeValues)
    {
        return result.IsSuccess ? new CreatedAtActionResult(actionName, null, routeValues, result.Value) : ToProblem(result.Error);
    }

    public static IActionResult ToProblem(Error error)
    {
        return error.Type switch
        {
            ErrorType.NotFound => new NotFoundObjectResult(ToProblemDetails(error, StatusCodes.Status404NotFound)),
            ErrorType.Conflict => new ConflictObjectResult(ToProblemDetails(error, StatusCodes.Status409Conflict)),
            ErrorType.Unauthorized => new UnauthorizedObjectResult(ToProblemDetails(error, StatusCodes.Status401Unauthorized)),
            ErrorType.Forbidden => new ObjectResult(ToProblemDetails(error, StatusCodes.Status403Forbidden)) { StatusCode = StatusCodes.Status403Forbidden },
            ErrorType.Gone => new ObjectResult(ToProblemDetails(error, StatusCodes.Status410Gone)) { StatusCode = StatusCodes.Status410Gone },
            ErrorType.Validation => new BadRequestObjectResult(ToProblemDetails(error, StatusCodes.Status400BadRequest)),
            _ => new ObjectResult(ToProblemDetails(error, StatusCodes.Status500InternalServerError)) { StatusCode = StatusCodes.Status500InternalServerError }
        };
    }

    private static ProblemDetails ToProblemDetails(Error error, int statusCode)
    {
        return new ProblemDetails
        {
            Status = statusCode,
            Title = error.Code,
            Detail = error.Description
        };
    }
}
