namespace CarpoolClub.Application.Settings.Queries.GetSetting;
public class GetSettingQueryHandler : IRequestHandler<GetSettingQuery, SettingDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IStringLocalizer<GetSettingQuery> _stringLocalizer;
    public GetSettingQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IStringLocalizer<GetSettingQuery> stringLocalizer)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _stringLocalizer = stringLocalizer;
    }

    public async Task<SettingDto> Handle(GetSettingQuery request, CancellationToken cancellationToken)
    {
        var setting = await _unitOfWork.Settings.GetAll().AsNoTracking()
            .ProjectTo<SettingDto>(_mapper.ConfigurationProvider)
            .SingleOrDefaultAsync(setting => setting.Id == request.Id);

        if (setting == null)
            throw new NotFoundException(_stringLocalizer["entityNotFound", "setting", request.Id.ToString()]);

        return setting;
    }
}
