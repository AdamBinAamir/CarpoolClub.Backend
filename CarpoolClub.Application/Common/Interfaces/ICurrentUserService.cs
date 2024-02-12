namespace CarpoolClub.Application.Common.Interfaces;
public interface ICurrentUserService
{
    Guid Id { get; }
    public Guid CompanyId { get; }
    List<Guid> CompanyExpertise { get; }
    List<Guid> CompanySubExpertise { get; }
    List<Guid> CompanyCustomerSegments { get; }
}
