namespace CarpoolClub.Domain.Entities;
public class FilterProfile : AuditableEntity
{
    public Guid UserId { get; set; }
    public string Name { get; set; }
    public Filter Filters { get; set; }
    public bool IsDefault { get; set; }
    public User User { get; set; }
}

public class Filter
{
    public List<Guid> Expertise { get; set; }
    public List<Guid> SubExpertise { get; set; }
    public List<Guid> Brands { get; set; }
    public List<Guid> CustomerSegments { get; set; }
    public List<Guid> Customers { get; set; }
    public List<Guid> Cities { get; set; }
    public int? WorthStart { get; set; }
    public int? WorthEnd { get; set; }
    public int? DistanceStart { get; set; }
    public int? DistanceEnd { get; set; }
}
