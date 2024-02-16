namespace CarpoolClub.Application.Settings.Commands.CreateSetting;
public class CreateSettingCommandValidator : AbstractValidator<CreateSettingCommand>
{
    IUnitOfWork _unitOfWork;
    public CreateSettingCommandValidator(IUnitOfWork unitOfWork, IStringLocalizer<CreateSettingCommand> localizer)
    {
        _unitOfWork = unitOfWork;

        RuleFor(x => x.TextColor).NotEmpty().WithMessage(localizer["fieldIsRequired", "TextColor"]);
        RuleFor(x => x.TextSize).NotEmpty().WithMessage(localizer["fieldIsRequired", "TextSize"]);
        RuleFor(x => x.UserId).NotEmpty().WithMessage(localizer["fieldIsRequired", "UserId"])
            .MustAsync(BeUniqueSetting).WithMessage(localizer["alreadyExists", "Setting"]);
        RuleFor(x => x.PrimaryColor).NotEmpty().WithMessage(localizer["fieldIsRequired", "PrimaryColor"]);
        RuleFor(x => x.SecondaryColor).NotEmpty().WithMessage(localizer["fieldIsRequired", "SecondaryColor"]);
    }

    private async Task<bool> BeUniqueSetting(Guid userId, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Settings.GetAll()
            .AllAsync(l => l.UserId != userId && l.IsDeleted != true, cancellationToken);
    }
}