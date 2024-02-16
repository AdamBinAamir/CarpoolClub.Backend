namespace CarpoolClub.Application.Settings.Queries.GetSetting;
public class GetSettingQuery : IRequest<SettingDto>
{
    public Guid Id { get; set; }
}
