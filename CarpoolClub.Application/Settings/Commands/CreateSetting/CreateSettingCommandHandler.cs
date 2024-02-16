namespace CarpoolClub.Application.Settings.Commands.CreateSetting;
public class CreateSettingCommandHandler : IRequestHandler<CreateSettingCommand, SettingDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateSettingCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<SettingDto> Handle(CreateSettingCommand request, CancellationToken cancellationToken)
    {
        var ride = _mapper.Map<Setting>(request);

        await _unitOfWork.Settings.CreateAsync(ride);
        await _unitOfWork.CompleteAsync();

        return _mapper.Map<SettingDto>(ride);
    }
}
