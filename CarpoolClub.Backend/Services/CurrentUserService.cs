namespace CarpoolClub.API.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _contextAccessor;
    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _contextAccessor = httpContextAccessor;

        var userId = _contextAccessor?.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        Id = userId != null ? Guid.Parse(userId) : Guid.Empty;
        
        var companyId = _contextAccessor?.HttpContext?.User?.FindFirstValue("CompanyId");
        CompanyId = companyId != null ? Guid.Parse(companyId) : Guid.Empty;

        var companyExpertyClaims = _contextAccessor?.HttpContext?.User?.FindAll("CompanyExperty");
        if (companyExpertyClaims != null)
            CompanyExpertise = companyExpertyClaims.Select(x => Guid.Parse(x.Value)).ToList();

        var companySubExpertyClaims = _contextAccessor?.HttpContext?.User?.FindAll("CompanySubExperty");
        if (companySubExpertyClaims != null)
            CompanySubExpertise = companySubExpertyClaims.Select(x => Guid.Parse(x.Value)).ToList();

        var companyCustomerSegments = _contextAccessor?.HttpContext?.User?.FindAll("CompanyCustomerSegment");
        if (companyCustomerSegments != null)
            CompanyCustomerSegments = companyCustomerSegments.Select(x => Guid.Parse(x.Value)).ToList();

    }

    public Guid Id { get; }
    public Guid CompanyId { get; }
    public List<Guid> CompanyExpertise { get; }
    public List<Guid> CompanySubExpertise { get; }
    public List<Guid> CompanyCustomerSegments { get; }
}
