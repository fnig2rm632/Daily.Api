using Daily.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace Daily.Api.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class BaseController : ControllerBase
{
    protected ActionResult HandleResult<T>(Result<T> result)
    {
        return result.IsSuccess
            ? Ok(result.Value)
            : MapError(result.Error);
    }

    protected ActionResult HandleResult(Result result)
    {
        return result.IsSuccess
            ? Ok()
            : MapError(result.Error);
    }

    private ActionResult MapError(Error error) => error.ErrorType switch
    {
        ErrorType.NotFound => NotFound(error.Message),
        ErrorType.Validation => BadRequest(error.Message),
        ErrorType.BusinessRule => UnprocessableEntity(error.Message),
        ErrorType.Conflict => Conflict(error.Message),
        ErrorType.Unavailable => StatusCode(StatusCodes.Status503ServiceUnavailable, error.Message),
        ErrorType.Timeout => StatusCode(StatusCodes.Status504GatewayTimeout, error.Message),
        _ => StatusCode(StatusCodes.Status500InternalServerError, error.Message)
    };
}
