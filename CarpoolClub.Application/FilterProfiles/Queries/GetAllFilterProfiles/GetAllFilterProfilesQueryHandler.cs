namespace CarpoolClub.Application.FilterProfiles.Queries.GetAllFilterProfiles;
public class GetAllFilterProfilesQueryHandler : IRequestHandler<GetAllFilterProfilesQuery, List<UserFiltersDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public GetAllFilterProfilesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<List<UserFiltersDto>> Handle(GetAllFilterProfilesQuery request, CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.Id;

        var userFilterProfiles = await _unitOfWork.FilterProfiles.GetAll()
                 .Where(filter => filter.UserId == currentUserId)
                 .ProjectToListAsync<UserFiltersDto>(_mapper.ConfigurationProvider);

        userFilterProfiles.Add(GetCompanyFilters(!userFilterProfiles.Any(profile => profile.IsDefault)));

        return userFilterProfiles;
    }


    private UserFiltersDto GetCompanyFilters(bool isDefault)
    {
        return new UserFiltersDto
        {
            Id = Guid.NewGuid(),
            IsDefault = isDefault,
            Name = "Company profile",
            UserId = _currentUserService.Id,
            Filters = new UserFilter
            {
                Expertise = _currentUserService.CompanyExpertise,
                SubExpertise = _currentUserService.CompanySubExpertise,
                CustomerSegments = _currentUserService.CompanyCustomerSegments
            }
        };
    }
}
