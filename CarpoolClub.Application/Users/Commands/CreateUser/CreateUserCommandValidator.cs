// Namespace declaration for the CreateUser commands in the application
namespace CarpoolClub.Application.Users.Commands.CreateUser
{
    // Validator class for validating CreateUserCommand using FluentValidation library
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        // Private field to store the Unit of Work dependency
        IUnitOfWork _unitOfWork;

        // Constructor to initialize the validator with the Unit of Work dependency
        public CreateUserCommandValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            // Validation rules for the CreateUserCommand properties using FluentValidation
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.")
                .Must(ValidationHelper.BeLettersAndDigitsOnly).WithMessage("Name is Invalid");

            RuleFor(x => x.UserName).NotEmpty().WithMessage("Username is required.")
                .MustAsync(BeUniqueUserName).WithMessage("Username already exists");

            RuleFor(x => x.EmailAddress).NotEmpty().WithMessage("Email Address is required.")
                .MustAsync(BeUniqueEmail).WithMessage("EmailAddress already exists")
                .Must(ValidationHelper.BeValidEmailAddress).WithMessage("Email Address is Invalid")
                .MaximumLength(50).WithMessage("Email Address should have Max 50 Characters");

            RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("PhoneNumber is required.")
                .MustAsync(BeUniquePhone).WithMessage("Phone Number already exists")
                .Must(ValidationHelper.BeValidPhoneNumber).WithMessage("Phone Number is Invalid")
                .MaximumLength(20).WithMessage("PhoneNumber should have Max 20 Characters");
        }

        // Method to check if the provided username is unique using Unit of Work
        private async Task<bool> BeUniqueUserName(string userName, CancellationToken cancellationToken)
        {
            return !await _unitOfWork.Users.GetAll()
                .AnyAsync(l => l.UserName == userName, cancellationToken);
        }

        // Method to check if the provided email address is unique using Unit of Work
        private async Task<bool> BeUniqueEmail(string email, CancellationToken cancellationToken)
        {
            return !await _unitOfWork.Users.GetAll()
                .AnyAsync(l => l.EmailAddress == email, cancellationToken);
        }

        // Method to check if the provided phone number is unique using Unit of Work
        private async Task<bool> BeUniquePhone(string phone, CancellationToken cancellationToken)
        {
            return !await _unitOfWork.Users.GetAll()
                .AnyAsync(l => l.PhoneNumber == phone, cancellationToken);
        }
    }
}
