namespace CarpoolClub.Application.Rides;
public class UserRideDto
{
    public Guid Id { get; set; }
    public string Departure { get; set; }
    public string Arrival { get; set; }
    public int PersonCapacity { get; set; }
    public int Price { get; set; }
    public DateTime DepartureTime { get; set; }
    public Guid CreatedBy { get; set; }
    public RideStatus Status { get; set; }

    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Ride, UserRideDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom
                (src => src.DepartureTime > DateTime.UtcNow ? RideStatus.Open : RideStatus.Expired));
        }
    }
}
