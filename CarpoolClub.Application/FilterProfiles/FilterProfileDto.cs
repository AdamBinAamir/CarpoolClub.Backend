namespace CarpoolClub.Application.FilterProfiles;
public class FilterProfileDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }

    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<FilterProfile, FilterProfileDto>();
        }
    }
}
