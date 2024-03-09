namespace CarpoolClub.Application.Settings.Commands.UpdateSetting;

// Validator for UpdateSettingCommand using FluentValidation
public class UpdateSettingCommandValidator : AbstractValidator<UpdateSettingCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    // Constructor to inject dependencies
    public UpdateSettingCommandValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        // Define rules for the properties of the UpdateSettingCommand
        // Each property should not be empty, and if it is, a custom error message is provided
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
        RuleFor(x => x.TextColor).NotEmpty().WithMessage("TextColor is required.");
        RuleFor(x => x.TextSize).NotEmpty().WithMessage("TextSize is required.");
        RuleFor(x => x.UserId).NotEmpty().WithMessage("SettingId is required.");
        RuleFor(x => x.PrimaryColor).NotEmpty().WithMessage("PrimaryColor is required.");
        RuleFor(x => x.SecondaryColor).NotEmpty().WithMessage("SecondaryColor is required.");
    }
}
