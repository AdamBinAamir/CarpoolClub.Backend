namespace CarpoolClub.Application.Rides.Commands.BookRide;
public class BookRideCommand : IRequest<RideDto>
{
    public Guid Id { get; set; }

    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<BookRideCommand, Ride>();
        }
    }
}
