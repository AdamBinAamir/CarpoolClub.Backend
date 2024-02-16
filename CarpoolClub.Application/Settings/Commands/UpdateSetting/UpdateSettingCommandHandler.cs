namespace CarpoolClub.Application.Settings.Commands.UpdateSetting;
public class UpdateSettingCommandHandler : IRequestHandler<UpdateSettingCommand, SettingDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IStringLocalizer<UpdateSettingCommand> _stringLocalizer;

    public UpdateSettingCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IStringLocalizer<UpdateSettingCommand> stringLocalizer)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _stringLocalizer = stringLocalizer;
    }
    public async Task<SettingDto> Handle(UpdateSettingCommand request, CancellationToken cancellationToken)
    {
        var setting = await _unitOfWork.Settings.GetAll()
            .SingleOrDefaultAsync(setting => setting.Id == request.Id);

        if (setting == null)
            throw new NotFoundException(_stringLocalizer["entityNotFound", "Setting", request.Id.ToString()]);

        var updatedSetting = _mapper.Map(request, setting);

        _unitOfWork.Settings.Update(updatedSetting);
        await _unitOfWork.CompleteAsync();

        var settingData = await _unitOfWork.Settings.GetAll()
            .SingleOrDefaultAsync(setting => setting.Id == request.Id);

        return _mapper.Map<SettingDto>(settingData);
    }
}
