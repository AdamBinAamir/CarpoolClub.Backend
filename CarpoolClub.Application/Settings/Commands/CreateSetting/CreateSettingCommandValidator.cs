namespace CarpoolClub.Application.Settings.Commands.CreateSetting;

// Validator for CreateSettingCommand using FluentValidation
public class CreateSettingCommandValidator : AbstractValidator<CreateSettingCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    // Constructor to inject dependencies
    public CreateSettingCommandValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        // Define rules for the properties of the CreateSettingCommand
        // Each property should not be empty, and if it is, a custom error message is provided
        RuleFor(x => x.TextColor).NotEmpty().WithMessage("TextColor is required.");
        RuleFor(x => x.TextSize).NotEmpty().WithMessage("TextSize is required.");
        RuleFor(x => x.UserId).NotEmpty().WithMessage("UserId is required.")
            .MustAsync(BeUniqueSetting).WithMessage("Setting already exists.");
        RuleFor(x => x.PrimaryColor).NotEmpty().WithMessage("PrimaryColor is required.");
        RuleFor(x => x.SecondaryColor).NotEmpty().WithMessage("SecondaryColor is required.");
    }

    // Custom asynchronous validation method to check if a setting with the same UserId already exists
    private async Task<bool> BeUniqueSetting(Guid userId, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Settings
            .GetAll()
            .AllAsync(l => l.UserId != userId && l.IsDeleted != true, cancellationToken);
    }
}
