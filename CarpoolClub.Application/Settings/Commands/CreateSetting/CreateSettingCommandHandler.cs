namespace CarpoolClub.Application.Settings.Commands.CreateSetting;

// Handler for processing CreateSettingCommand
public class CreateSettingCommandHandler : IRequestHandler<CreateSettingCommand, SettingDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    // Constructor to inject dependencies
    public CreateSettingCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // Implementation of the Handle method to process the command
    public async Task<SettingDto> Handle(CreateSettingCommand request, CancellationToken cancellationToken)
    {
        // Map the CreateSettingCommand to a Setting entity using AutoMapper
        var setting = _mapper.Map<Setting>(request);

        // Save the newly created setting entity to the repository through the Unit of Work
        await _unitOfWork.Settings.CreateAsync(setting);

        // Complete the Unit of Work to persist changes
        await _unitOfWork.CompleteAsync();

        // Map the saved setting entity to a SettingDto and return it
        return _mapper.Map<SettingDto>(setting);
    }
}
