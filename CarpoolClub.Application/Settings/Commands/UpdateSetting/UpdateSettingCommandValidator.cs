namespace CarpoolClub.Application.Settings.Commands.UpdateSetting;
public class UpdateSettingCommandValidator : AbstractValidator<UpdateSettingCommand>
{
    IUnitOfWork _unitOfWork;
    public UpdateSettingCommandValidator(IUnitOfWork unitOfWork, IStringLocalizer<UpdateSettingCommand> localizer)
    {
        _unitOfWork = unitOfWork;

        RuleFor(x => x.Id).NotEmpty().WithMessage(localizer["fieldIsRequired", "id"]);

        RuleFor(x => x.TextColor).NotEmpty().WithMessage(localizer["fieldIsRequired", "TextColor"]);

        RuleFor(x => x.TextSize).NotEmpty().WithMessage(localizer["fieldIsRequired", "TextSize"]);

        RuleFor(x => x.UserId).NotEmpty().WithMessage(localizer["fieldIsRequired", "SettingId"]);

        RuleFor(x => x.PrimaryColor).NotEmpty().WithMessage(localizer["fieldIsRequired", "PrimaryColor"]);

        RuleFor(x => x.SecondaryColor).NotEmpty().WithMessage(localizer["fieldIsRequired", "SecondaryColor"]);
    }
}