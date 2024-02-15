namespace CarpoolClub.Application.Rides.Queries.GetFilteredRides;
public class GetFilteredRidesQuery : IRequest<List<RideDto>>
{
    public string? Departure { get; set; }
    public string? Arrival { get; set; }
    public DateTime? DepartureTime { get; set; }
}
