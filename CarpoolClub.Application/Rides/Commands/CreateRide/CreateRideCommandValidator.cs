namespace CarpoolClub.Application.Rides.Commands.CreateRide;
public class CreateRideCommandValidator : AbstractValidator<CreateRideCommand>
{
    public CreateRideCommandValidator()
    {
        RuleFor(x => x.Departure).NotEmpty().WithMessage("Departure is required.");
        RuleFor(x => x.Arrival).NotEmpty().WithMessage("Arrival  is required.");
        RuleFor(x => x.DepartureTime).NotEmpty().WithMessage("DepartureTime  is required.");
        RuleFor(x => x.PersonCapacity).NotEmpty().WithMessage("PersonCapacity  is required.");
        RuleFor(x => x.Price).NotEmpty().WithMessage("Price  is required.");
    }
}