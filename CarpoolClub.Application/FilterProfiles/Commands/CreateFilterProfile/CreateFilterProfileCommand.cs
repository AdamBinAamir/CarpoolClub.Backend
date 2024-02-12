namespace CarpoolClub.Application.FilterProfiles.Commands.CreateFilterProfile;
public class CreateFilterProfileCommand : IRequest<FilterProfileDto>
{
    public string Name { get; set; }
    public bool IsDefault { get; set; }
    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateFilterProfileCommand, FilterProfile>();
        }
    }
}
