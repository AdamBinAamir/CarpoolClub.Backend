namespace CarpoolClub.Application.Locations;
public class LocationDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }

    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Location, LocationDto>();
        }
    }
}
