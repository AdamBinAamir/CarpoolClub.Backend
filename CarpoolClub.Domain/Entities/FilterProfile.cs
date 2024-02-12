namespace CarpoolClub.Domain.Entities;
public class FilterProfile : AuditableEntity
{
    public Guid UserId { get; set; }
    public string Name { get; set; }
    public bool IsDefault { get; set; }
    public User User { get; set; }
}


