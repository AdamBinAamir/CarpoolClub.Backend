namespace CarpoolClub.Application.Users.Commands.CreateUser;
public class CreateUserCommand : IRequest<UserDto>
{
    public string UserName { get; set; }
    public string EmailAddress { get; set; }
    public string PhoneNumber { get; set; }
    public string Password { get; set; }
    public string Name { get; set; }
    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateUserCommand, User>();
        }
    }
}
