using CarpoolClub.Application.Common.Security;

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
        var user = await _unitOfWork.Users.GetAll().Include(x => x.Setting)
            .SingleOrDefaultAsync(x => x.EmailAddress == request.EmailAddress, cancellationToken);

        if (user is null || !PasswordHelper.Verify(user.Password, request.Password, out var needsRehash))
            return null;

        if (needsRehash)
        {
            user.Password = PasswordHelper.Hash(request.Password);
            _unitOfWork.Users.Update(user);
            await _unitOfWork.CompleteAsync(cancellationToken);
        }

        return _mapper.Map<UserDto>(user);
    }
}
