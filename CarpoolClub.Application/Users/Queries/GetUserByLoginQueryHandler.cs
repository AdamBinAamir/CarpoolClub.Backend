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
        var user = await _unitOfWork.Users.GetAll().AsNoTracking()
            .Where(x => x.EmailAddress == request.EmailAddress && x.Password == request.Password)
            .SingleOrDefaultAsync();

        //if (user is not null)
        //{
        //    var loggedInUser = _mapper.Map<UserDto>(user);
        //    loggedInUser.CompanySubExpertise = loggedInUser.CompanySubExpertise
        //        .Where(subExperty => subExperty != Guid.Empty)
        //        .ToList();

        //    return loggedInUser;
        //}

        throw new UnAuthorizedException("Ongeldige gebruikersnaam of wachtwoord.");
    }
}
