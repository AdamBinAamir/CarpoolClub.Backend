namespace CarpoolClub.Application.Users.Commands.CreateUser;
public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    IUnitOfWork _unitOfWork;
    public CreateUserCommandValidator(IUnitOfWork unitOfWork, IStringLocalizer<CreateUserCommand> localizer)
    {
        _unitOfWork = unitOfWork;

        RuleFor(x => x.Name).NotEmpty().WithMessage(localizer["fieldIsRequired", "Name"])
            .Must(ValidationHelper.BeLettersAndDigitsOnly).WithMessage(localizer["isNotValid", "Name"]);

        RuleFor(x => x.UserName).NotEmpty().WithMessage(localizer["fieldIsRequired", "UserName"])
            .MustAsync(BeUniqueUserName).WithMessage(localizer["alreadyExists", "UserName"]);

        RuleFor(x => x.EmailAddress).NotEmpty().WithMessage(localizer["fieldIsRequired", "EmailAddress"])
            .MustAsync(BeUniqueEmail).WithMessage(localizer["alreadyExists", "EmailAddress"])
           .Must(ValidationHelper.BeValidEmailAddress).WithMessage(localizer["isNotValid", "EmailAddress"])
           .MaximumLength(50).WithMessage(localizer["shouldHaveMaxCharacters", "EmailAddress", "50"]);

        RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage(localizer["fieldIsRequired", "PhoneNumber"])
            .MustAsync(BeUniquePhone).WithMessage(localizer["alreadyExists", "PhoneNumber"])
            .Must(ValidationHelper.BeValidPhoneNumber).WithMessage(localizer["isNotValid", "PhoneNumber"])
            .MaximumLength(20).WithMessage(localizer["shouldHaveMaxCharacters", "PhoneNumber", "20"]);
    }

    private async Task<bool> BeUniqueUserName(string userName, CancellationToken cancellationToken)
    {
        return !await _unitOfWork.Users.GetAll()
            .AnyAsync(l => l.UserName == userName, cancellationToken);
    }
    private async Task<bool> BeUniqueEmail(string email, CancellationToken cancellationToken)
    {
        return !await _unitOfWork.Users.GetAll()
            .AnyAsync(l => l.EmailAddress == email, cancellationToken);
    }
    private async Task<bool> BeUniquePhone(string phone, CancellationToken cancellationToken)
    {
        return !await _unitOfWork.Users.GetAll()
            .AnyAsync(l => l.PhoneNumber == phone, cancellationToken);
    }
}