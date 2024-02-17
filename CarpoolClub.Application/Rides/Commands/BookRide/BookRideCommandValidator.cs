namespace CarpoolClub.Application.Rides.Commands.BookRide;
public class BookRideCommandValidator : AbstractValidator<BookRideCommand>
{
    public BookRideCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
    }
}