namespace CarpoolClub.Application.Settings.Commands.CreateSetting;
public class CreateSettingCommand : IRequest<SettingDto>
{
    public Guid UserId { get; set; }
    public int TextSize { get; set; }
    public string TextColor { get; set; }
    public string PrimaryColor { get; set; }
    public string SecondaryColor { get; set; }

    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateSettingCommand, Setting>();
        }
    }
}
