namespace CarpoolClub.Application.FilterProfiles.Commands.UpdateFilterProfile;
public class UpdateFilterProfileCommand:IRequest<FilterProfileDto>
{
    public Guid Id { get; set; }
    public CreateFilterCommand Filters { get; set; }
    public bool IsDefault { get; set; }
    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<UpdateFilterProfileCommand, FilterProfile>();
        }
    }
}
