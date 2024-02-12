namespace CarpoolClub.Application.FilterProfiles.Queries;
public class UserFiltersDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; }
    public bool IsDefault { get; set; }
    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<FilterProfile, UserFiltersDto>();
        }
    }
}
