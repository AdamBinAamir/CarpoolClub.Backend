namespace CarpoolClub.Application.FilterProfiles.Commands.CreateFilterProfile;
public class CreateFilterProfileCommand : IRequest<FilterProfileDto>
{
    public string Name { get; set; }
    public CreateFilterCommand Filters { get; set; }
    public bool IsDefault { get; set; }
    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateFilterProfileCommand, FilterProfile>();
        }
    }
}
public class CreateFilterCommand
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
            CreateMap<CreateFilterCommand, Filter>();
        }
    }
}
