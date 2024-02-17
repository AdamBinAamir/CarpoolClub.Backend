namespace CarpoolClub.Application.Settings.Commands.UpdateSetting;
public class UpdateSettingCommandValidator : AbstractValidator<UpdateSettingCommand>
{
    IUnitOfWork _unitOfWork;
    public UpdateSettingCommandValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
        RuleFor(x => x.TextColor).NotEmpty().WithMessage("TextColor is required.");
        RuleFor(x => x.TextSize).NotEmpty().WithMessage("TextSize is required.");
        RuleFor(x => x.UserId).NotEmpty().WithMessage("SettingId is required.");
        RuleFor(x => x.PrimaryColor).NotEmpty().WithMessage("PrimaryColor is required.");
        RuleFor(x => x.SecondaryColor).NotEmpty().WithMessage("SecondaryColor is required.");
    }
}