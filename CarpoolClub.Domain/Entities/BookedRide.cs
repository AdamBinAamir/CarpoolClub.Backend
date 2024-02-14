namespace CarpoolClub.Domain.Entities;
public class BookedRide : AuditableEntity
{
    public Guid RideId { get; set; }
    public Guid UserId { get; set; }
    public Ride Ride { get; set; }
    public User User { get; set; }
}