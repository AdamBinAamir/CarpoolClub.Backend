namespace CarpoolClub.Application.Settings.Commands.UpdateSetting;
public class UpdateSettingCommandHandler : IRequestHandler<UpdateSettingCommand, SettingDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateSettingCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<SettingDto> Handle(UpdateSettingCommand request, CancellationToken cancellationToken)
    {
        var setting = await _unitOfWork.Settings.GetAll()
            .SingleOrDefaultAsync(setting => setting.Id == request.Id);

        if (setting == null)
            throw new NotFoundException($"Setting entity Not Found {request.Id}");

        var updatedSetting = _mapper.Map(request, setting);

        _unitOfWork.Settings.Update(updatedSetting);
        await _unitOfWork.CompleteAsync();

        var settingData = await _unitOfWork.Settings.GetAll()
            .SingleOrDefaultAsync(setting => setting.Id == request.Id);

        return _mapper.Map<SettingDto>(settingData);
    }
}
