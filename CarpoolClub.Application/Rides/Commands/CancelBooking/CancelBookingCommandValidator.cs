namespace CarpoolClub.Application.Rides.Commands.CancelBooking;
public class CancelBookingCommandValidator : AbstractValidator<CancelBookingCommand>
{
    public CancelBookingCommandValidator()
    {
        RuleFor(x => x.RideId).NotEmpty().WithMessage("RideId is required.");
    }
}
