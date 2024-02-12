namespace CarpoolClub.Application.Users;
public class CurrentUserDto
{
    public CurrentUserDto(string name, string emailAddress, string phoneNumber)
    {
        Name = name;
        EmailAddress = emailAddress;
        PhoneNumber = phoneNumber;
    }
    public string Name { get; set; }
    public string EmailAddress { get; set; }
    public string PhoneNumber { get; set; }
}
