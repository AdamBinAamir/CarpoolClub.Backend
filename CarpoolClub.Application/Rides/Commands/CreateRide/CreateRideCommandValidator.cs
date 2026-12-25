namespace CarpoolClub.Application.Rides.Commands.CreateRide;
public class CreateRideCommandValidator : AbstractValidator<CreateRideCommand>
{
    public CreateRideCommandValidator()
    {
        RuleFor(x => x.Departure).NotEmpty().WithMessage("Departure is required.");
        RuleFor(x => x.Arrival).NotEmpty().WithMessage("Arrival is required.");
        RuleFor(x => x).Must(x => !string.Equals(x.Departure?.Trim(), x.Arrival?.Trim(), StringComparison.OrdinalIgnoreCase))
            .WithMessage("Departure and arrival must be different.")
            .When(x => !string.IsNullOrWhiteSpace(x.Departure) && !string.IsNullOrWhiteSpace(x.Arrival));
        RuleFor(x => x.DepartureTime).GreaterThan(DateTime.UtcNow).WithMessage("Departure time must be in the future.");
        RuleFor(x => x.PersonCapacity).InclusiveBetween(1, 8).WithMessage("Seats must be between 1 and 8.");
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0).WithMessage("Price cannot be negative.");
    }
}
