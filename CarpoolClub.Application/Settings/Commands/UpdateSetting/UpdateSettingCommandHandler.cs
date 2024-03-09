namespace CarpoolClub.Application.Settings.Commands.UpdateSetting;

// Handler for processing UpdateSettingCommand
public class UpdateSettingCommandHandler : IRequestHandler<UpdateSettingCommand, SettingDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    // Constructor to inject dependencies
    public UpdateSettingCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // Implementation of the Handle method to process the command
    public async Task<SettingDto> Handle(UpdateSettingCommand request, CancellationToken cancellationToken)
    {
        // Retrieve the setting to be updated from the repository
        var setting = await _unitOfWork.Settings.GetAll()
            .SingleOrDefaultAsync(setting => setting.Id == request.Id);

        // If the setting is not found, throw a NotFoundException
        if (setting == null)
            throw new NotFoundException($"Setting entity Not Found {request.Id}");

        // Map the properties of the UpdateSettingCommand to the existing setting entity
        var updatedSetting = _mapper.Map(request, setting);

        // Update the setting in the repository through the Unit of Work
        _unitOfWork.Settings.Update(updatedSetting);

        // Complete the Unit of Work to persist changes
        await _unitOfWork.CompleteAsync();

        // Retrieve the updated setting from the repository
        var settingData = await _unitOfWork.Settings.GetAll()
            .SingleOrDefaultAsync(setting => setting.Id == request.Id);

        // Map the updated setting entity to a SettingDto and return it
        return _mapper.Map<SettingDto>(settingData);
    }
}
