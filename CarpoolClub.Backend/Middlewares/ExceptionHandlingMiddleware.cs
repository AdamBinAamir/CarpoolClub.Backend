namespace CarpoolClub.API.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        var currentUserService = (ICurrentUserService)context.RequestServices.GetService(typeof(ICurrentUserService));
        
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            switch (exception)
            {
                case ValidationException validationException:
                    await HandleValidationException(context, validationException, currentUserService);
                    break;
                case NotFoundException notFoundException:
                    await HandleNotFoundException(context, notFoundException, currentUserService);
                    break;
                case UnAuthorizedException unAuthorizedException:
                    await HandleUnAthorizedException(context, unAuthorizedException, currentUserService);
                    break;
                case ConflictException conflictException:
                    await HandleConflictException(context, conflictException, currentUserService);
                    break;
                case Exception internalServerException:
                    await HandleInternalServerException(context, internalServerException, currentUserService);
                    break;
            }
        }
    }

    private async Task HandleValidationException(HttpContext httpContext, ValidationException exception, ICurrentUserService currentUserService)
    {
        _logger.LogError("UserId: {@UserId}, ValidationException: {@Exception}", currentUserService.Id, JsonSerializer.Serialize(exception.Errors));
        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        await httpContext.Response.WriteAsJsonAsync(new ApiError(exception.Errors));
    }

    private async Task HandleNotFoundException(HttpContext httpContext, NotFoundException exception, ICurrentUserService currentUserService)
    {
        _logger.LogError("UserId: {@UserId}, NotFoundException: {@Exception}", currentUserService.Id, JsonSerializer.Serialize(exception.Message));
        httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
        await httpContext.Response.WriteAsJsonAsync(new ApiError(exception.Message));
    }
    
    private async Task HandleUnAthorizedException(HttpContext httpContext, UnAuthorizedException exception, ICurrentUserService currentUserService)
    {
        _logger.LogError("UserId: {@UserId}, UnAthorizedException: {@Exception}", currentUserService.Id, JsonSerializer.Serialize(exception.Message));
        httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await httpContext.Response.WriteAsJsonAsync(new ApiError(exception.Message));
    }

    private async Task HandleConflictException(HttpContext httpContext, ConflictException exception, ICurrentUserService currentUserService)
    {
        _logger.LogWarning("UserId: {@UserId}, ConflictException: {@Exception}", currentUserService.Id, exception.Message);
        httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
        await httpContext.Response.WriteAsJsonAsync(new ApiError(exception.Message));
    }

    private async Task HandleInternalServerException(HttpContext httpContext, Exception exception, ICurrentUserService currentUserService)
    {
        // Log the full exception server-side, but never return internal messages to the client.
        _logger.LogError(exception, "UserId: {@UserId}, InternalServerException", currentUserService.Id);
        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(new ApiError("An unexpected error occurred. Please try again later."));
    }
}
