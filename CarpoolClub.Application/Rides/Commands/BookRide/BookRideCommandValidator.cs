namespace CarpoolClub.Application.Rides.Commands.BookRide;
public class BookRideCommandValidator : AbstractValidator<BookRideCommand>
{
    IUnitOfWork _unitOfWork;
    public BookRideCommandValidator(IUnitOfWork unitOfWork, IStringLocalizer<BookRideCommand> localizer)
    {
        _unitOfWork = unitOfWork;

        RuleFor(x => x.Id).NotEmpty().WithMessage(localizer["fieldIsRequired", "id"]);
        //RuleFor(x => x.Departure).NotEmpty().WithMessage(localizer["fieldIsRequired", "Departure"]);
        //RuleFor(x => x.Arrival).NotEmpty().WithMessage(localizer["fieldIsRequired", "Arrival"]);
        //RuleFor(x => x.DepartureTime).NotEmpty().WithMessage(localizer["fieldIsRequired", "DepartureTime"]);
        //RuleFor(x => x.PersonCapacity).NotEmpty().WithMessage(localizer["fieldIsRequired", "PersonCapacity"]);
        //RuleFor(x => x.Price).NotEmpty().WithMessage(localizer["fieldIsRequired", "Price"]);

        //.MustAsync(BeUniqueName).WithMessage(localizer["alreadyExists", "RideName"])
        //.Must(ValidationHelper.BeLettersAndDigitsOnly).WithMessage(localizer["isNotValid", "RideName"]);
    }

    //private async Task<bool> BeUniqueName(string name, CancellationToken cancellationToken)
    //{
    //    return await _unitOfWork.Rides.GetAll()
    //        .AllAsync(l => l.Name != name, cancellationToken);
    //}
}