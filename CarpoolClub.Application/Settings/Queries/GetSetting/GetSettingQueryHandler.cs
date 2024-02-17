namespace CarpoolClub.Application.Settings.Queries.GetSetting;
public class GetSettingQueryHandler : IRequestHandler<GetSettingQuery, SettingDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetSettingQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<SettingDto> Handle(GetSettingQuery request, CancellationToken cancellationToken)
    {
        var setting = await _unitOfWork.Settings.GetAll().AsNoTracking()
            .ProjectTo<SettingDto>(_mapper.ConfigurationProvider)
            .SingleOrDefaultAsync(setting => setting.Id == request.Id);

        if (setting == null)
            throw new NotFoundException($"Setting entity Not Found {request.Id}");

        return setting;
    }
}
