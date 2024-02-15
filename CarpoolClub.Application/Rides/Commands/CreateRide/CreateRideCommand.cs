namespace CarpoolClub.Application.Rides.Commands.CreateRide;
public class CreateRideCommand : IRequest<RideDto>
{
    public string Departure { get; set; }
    public string Arrival { get; set; }
    public int PersonCapacity { get; set; }
    public int Price { get; set; }
    public DateTime DepartureTime { get; set; }

    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateRideCommand, Ride>();
        }
    }
}
