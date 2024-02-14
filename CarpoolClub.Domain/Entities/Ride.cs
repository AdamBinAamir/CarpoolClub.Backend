namespace CarpoolClub.Domain.Entities;
public class Ride : AuditableEntity
{
    public string Departure { get; set; }
    public string Arrival { get; set; }
    public int PersonCapacity { get; set; }
    public int Price { get; set; }
    public DateTime DepartureTime { get; set; }
}
