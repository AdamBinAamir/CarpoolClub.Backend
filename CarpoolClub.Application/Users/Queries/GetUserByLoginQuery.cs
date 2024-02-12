namespace CarpoolClub.Application.Users.Queries;
public class GetUserByLoginQuery:IRequest<UserDto>
{
    public string EmailAddress { get; set; }
    public string Password { get; set; }
}
