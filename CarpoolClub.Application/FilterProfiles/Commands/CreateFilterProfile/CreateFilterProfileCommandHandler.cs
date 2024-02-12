namespace CarpoolClub.Application.FilterProfiles.Commands.CreateFilterProfile;
public class CreateFilterProfileCommandHandler : IRequestHandler<CreateFilterProfileCommand, FilterProfileDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateFilterProfileCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }
    public async Task<FilterProfileDto> Handle(CreateFilterProfileCommand request, CancellationToken cancellationToken)
    {
        var filterProfile = _mapper.Map<FilterProfile>(request);
        filterProfile.UserId = _currentUserService.Id;

        await _unitOfWork.FilterProfiles.CreateAsync(filterProfile);
        await _unitOfWork.CompleteAsync();

        return _mapper.Map<FilterProfileDto>(filterProfile);
    }
}
