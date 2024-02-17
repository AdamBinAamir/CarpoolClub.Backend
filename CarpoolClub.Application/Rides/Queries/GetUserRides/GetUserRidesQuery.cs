namespace CarpoolClub.Application.Rides.Queries.GetUserRides;
public class GetUserRidesQuery : IRequest<List<RideDto>>
{
    public Guid userId { get; set; }
}
