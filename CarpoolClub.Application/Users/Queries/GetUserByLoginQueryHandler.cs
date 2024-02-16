namespace CarpoolClub.Application.Users.Queries;
public class GetUserByLoginQueryHandler : IRequestHandler<GetUserByLoginQuery, UserDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetUserByLoginQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }
    public async Task<UserDto> Handle(GetUserByLoginQuery request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetAll().AsNoTracking().Include(x => x.Setting)
            .Where(x => x.EmailAddress == request.EmailAddress && x.Password == request.Password)
            .SingleOrDefaultAsync();

        if (user is not null)
        {
            var loggedInUser = _mapper.Map<UserDto>(user);
            return loggedInUser;
        }
        return null;
        //throw new UnAuthorizedException("Invalid Email or Password.");
    }
}
