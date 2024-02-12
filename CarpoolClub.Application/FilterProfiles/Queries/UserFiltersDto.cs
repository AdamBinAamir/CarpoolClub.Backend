namespace CarpoolClub.Application.FilterProfiles.Queries;
public class UserFiltersDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; }
    public UserFilter Filters { get; set; }
    public bool IsDefault { get; set; }
    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<FilterProfile, UserFiltersDto>();
        }
    }
}
public class UserFilter
{
    public List<Guid> Expertise { get; set; }
    public List<Guid> SubExpertise { get; set; }
    public List<Guid> Brands { get; set; }
    public List<Guid> CustomerSegments { get; set; }
    public List<Guid> Customers { get; set; }
    public List<Guid> Cities { get; set; }
    public int? WorthStart { get; set; }
    public int? WorthEnd { get; set; }
    public int? DistanceStart { get; set; }
    public int? DistanceEnd { get; set; }

    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Filter, UserFilter>();
        }
    }
}

