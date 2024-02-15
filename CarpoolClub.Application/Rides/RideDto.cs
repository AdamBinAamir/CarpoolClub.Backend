namespace CarpoolClub.Application.Rides;
public class RideDto
{
    public Guid Id { get; set; }
    public string Departure { get; set; }
    public string Arrival { get; set; }
    public int PersonCapacity { get; set; }
    public int Price { get; set; }
    public DateTime DepartureTime { get; set; }
    public Guid CreatedBy { get; set; }

    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Ride, RideDto>();
        }
    }
}
