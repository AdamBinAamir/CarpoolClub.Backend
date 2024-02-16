namespace CarpoolClub.Application.Users.Queries;
public class UserDto
{
    public Guid Id { get; set; }
    public Guid SettingId { get; set; }
    public string Name { get; set; }
    public string UserName { get; set; }
    public string EmailAddress { get; set; }
    public string PhoneNumber { get; set; }

    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.SettingId, config => config.MapFrom(src => src.Setting.Id));
        }
    }
}

