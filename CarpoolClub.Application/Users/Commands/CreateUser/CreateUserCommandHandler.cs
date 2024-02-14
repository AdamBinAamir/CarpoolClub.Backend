namespace CarpoolClub.Application.Users.Commands.CreateUser;
public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly IStringLocalizer<CreateUserCommandHandler> _stringLocalizer;

    public CreateUserCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService, IStringLocalizer<CreateUserCommandHandler> stringLocalizer)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
        _stringLocalizer = stringLocalizer;
    }
    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = _mapper.Map<User>(request);
        await _unitOfWork.Users.CreateAsync(user);
        await _unitOfWork.CompleteAsync();

        var userData = await _unitOfWork.Users.GetAll()
            .SingleOrDefaultAsync(userData => userData.Id == user.Id);

        return _mapper.Map<UserDto>(userData);
    }
}
