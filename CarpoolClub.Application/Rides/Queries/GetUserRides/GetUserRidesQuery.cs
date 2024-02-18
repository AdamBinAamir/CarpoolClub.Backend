namespace CarpoolClub.Application.Rides.Queries.GetUserRides;
public class GetUserRidesQuery : IRequest<List<UserRideDto>>
{
    public Guid userId { get; set; }
}
