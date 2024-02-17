namespace CarpoolClub.Application.Settings.Commands.CreateSetting;
public class CreateSettingCommandValidator : AbstractValidator<CreateSettingCommand>
{
    IUnitOfWork _unitOfWork;
    public CreateSettingCommandValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(x => x.TextColor).NotEmpty().WithMessage("TextColor is required.");
        RuleFor(x => x.TextSize).NotEmpty().WithMessage("TextSize is required.");
        RuleFor(x => x.UserId).NotEmpty().WithMessage("UserId is required.")
            .MustAsync(BeUniqueSetting).WithMessage("Setting already exists.");
        RuleFor(x => x.PrimaryColor).NotEmpty().WithMessage("PrimaryColor is required.");
        RuleFor(x => x.SecondaryColor).NotEmpty().WithMessage("SecondaryColor is required.");
    }

    private async Task<bool> BeUniqueSetting(Guid userId, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Settings.GetAll()
            .AllAsync(l => l.UserId != userId && l.IsDeleted != true, cancellationToken);
    }
}