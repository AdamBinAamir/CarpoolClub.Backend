namespace CarpoolClub.Application.Rides.Commands.BookRide;

// Validator for BookRideCommand using FluentValidation
public class BookRideCommandValidator : AbstractValidator<BookRideCommand>
{
    // Constructor where validation rules are defined
    public BookRideCommandValidator()
    {
        // Define a rule for the 'Id' property of the BookRideCommand
        // The 'Id' should not be empty, and if it is, a custom error message is provided
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
    }
}
