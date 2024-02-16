namespace CarpoolClub.Application.Users;
public class CurrentUserDto
{
    public CurrentUserDto(string userId, string settingId, string name, string emailAddress, string phoneNumber)
    {
        UserId = userId;
        SettingId = settingId;
        Name = name;
        EmailAddress = emailAddress;
        PhoneNumber = phoneNumber;
    }
    public string UserId { get; set; }
    public string SettingId { get; set; }
    public string Name { get; set; }
    public string EmailAddress { get; set; }
    public string PhoneNumber { get; set; }
}
