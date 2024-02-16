namespace CarpoolClub.Application.Settings;
public class SettingDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int TextSize { get; set; }
    public string TextColor { get; set; }
    public string PrimaryColor { get; set; }
    public string SecondaryColor { get; set; }

    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Setting, SettingDto>();
        }
    }
}
