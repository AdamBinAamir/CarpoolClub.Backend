namespace CarpoolClub.Application.FilterProfiles.Queries.GetFilterProfileById;
public class GetFilterProfileByIdQueryHandler : IRequestHandler<GetFilterProfileByIdQuery, UserFiltersDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public GetFilterProfileByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<UserFiltersDto> Handle(GetFilterProfileByIdQuery request, CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.Id;

        var userFilterProfile = await _unitOfWork.FilterProfiles.GetAll()
                 .Where(filter => filter.UserId == currentUserId)
                 .Where(x => x.Id == request.Id)
                 .ProjectTo<UserFiltersDto>(_mapper.ConfigurationProvider)
                 .SingleOrDefaultAsync();

        if (userFilterProfile == null)
            throw new NotFoundException($"Filter profile with id {request.Id} not found.");

        return userFilterProfile;
    }
}
