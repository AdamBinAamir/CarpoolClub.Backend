namespace CarpoolClub.Application.Common.Behaviours;
public class LoggingBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    private readonly ILogger _logger;
    private readonly ICurrentUserService _currentuser;

    public LoggingBehaviour(ILogger<TRequest> logger, ICurrentUserService currentuser)
    {
        _logger = logger;
        _currentuser = currentuser;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Request Started by UserId: {@UserId}, Request: {@Request}", _currentuser.Id, JsonSerializer.Serialize(request));

        var response = await next();

        _logger.LogInformation("Request Completed by UserId: {@UserId}, Response: {@Response}", _currentuser.Id, JsonSerializer.Serialize(response));

        return response;
    }

}
