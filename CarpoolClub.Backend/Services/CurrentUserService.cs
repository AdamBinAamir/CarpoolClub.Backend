namespace CarpoolClub.API.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _contextAccessor;
    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _contextAccessor = httpContextAccessor;

        var userId = _contextAccessor?.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        Id = userId != null ? Guid.Parse(userId) : Guid.Empty;
    }

    public Guid Id { get; }
}
