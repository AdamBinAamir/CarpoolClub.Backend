namespace CarpoolClub.Application.FilterProfiles.Commands.CreateFilterProfile;
public class CreateFilterProfileCommandValidator : AbstractValidator<CreateFilterProfileCommand>
{
    IUnitOfWork _unitOfWork;
    ICurrentUserService _currentUserService;
    public CreateFilterProfileCommandValidator(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IStringLocalizer<CreateFilterProfileCommand> localizer)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;

        RuleFor(x => x.Name).NotEmpty().WithMessage(localizer["fieldIsRequired", "FilterProfileName"])
            .MustAsync(BeUniqueName).WithMessage(localizer["alreadyExists", "FilterProfileName"])
            .MinimumLength(6).WithMessage(localizer["shouldHaveMinCharacters", "FilterProfileName", "6"])
            .MaximumLength(20).WithMessage(localizer["shouldHaveMaxCharacters", "FilterProfileName", "20"])
            .Must(ValidationHelper.BeLettersAndDigitsOnly).WithMessage(localizer["isNotValid", "FilterProfileName"]);

        RuleFor(x => x)
               .MustAsync(BeLessThanTen).WithMessage(localizer["filterProfileLimit"]);
    }

    private async Task<bool> BeUniqueName(string name, CancellationToken cancellationToken)
    {
        return !await _unitOfWork.FilterProfiles.GetAll()
            .Where(x => x.UserId == _currentUserService.Id)
            .AnyAsync(l => l.Name == name, cancellationToken);
    }
   
    private async Task<bool> BeLessThanTen(CreateFilterProfileCommand createFilterProfileCommand, CancellationToken cancellationToken)
    {
        var filters = await _unitOfWork.FilterProfiles.GetAll()
            .Where(x => x.UserId == _currentUserService.Id).CountAsync(cancellationToken);

        return !(filters >= 10);
    }
}