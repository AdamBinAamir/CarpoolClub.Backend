namespace CarpoolClub.Application.Rides.Commands.CreateRide;

// Validator for CreateRideCommand using FluentValidation
public class CreateRideCommandValidator : AbstractValidator<CreateRideCommand>
{
    // Constructor where validation rules are defined
    public CreateRideCommandValidator()
    {
        // Define rules for the properties of the CreateRideCommand
        // Each property should not be empty, and if it is, a custom error message is provided
        RuleFor(x => x.Departure).NotEmpty().WithMessage("Departure is required.");
        RuleFor(x => x.Arrival).NotEmpty().WithMessage("Arrival is required.");
        RuleFor(x => x.DepartureTime).NotEmpty().WithMessage("DepartureTime is required.");
        RuleFor(x => x.PersonCapacity).NotEmpty().WithMessage("PersonCapacity is required.");
        RuleFor(x => x.Price).NotEmpty().WithMessage("Price is required.");
    }
}
