namespace CarpoolClub.Application.Settings.Queries.GetSetting;

// Handler for processing GetSettingQuery
public class GetSettingQueryHandler : IRequestHandler<GetSettingQuery, SettingDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    // Constructor to inject dependencies
    public GetSettingQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // Implementation of the Handle method to process the query
    public async Task<SettingDto> Handle(GetSettingQuery request, CancellationToken cancellationToken)
    {
        // Retrieve the setting using the specified Id from the repository
        var setting = await _unitOfWork.Settings
            .GetAll()
            .AsNoTracking()
            .ProjectTo<SettingDto>(_mapper.ConfigurationProvider)
            .SingleOrDefaultAsync(setting => setting.Id == request.Id);

        // If the setting is not found, throw a NotFoundException
        if (setting == null)
            throw new NotFoundException($"Setting entity Not Found {request.Id}");

        // Return the retrieved setting
        return setting;
    }
}
