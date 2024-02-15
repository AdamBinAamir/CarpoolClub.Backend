namespace CarpoolClub.Application.Rides.Commands.CreateRide;
public class CreateRideCommandValidator : AbstractValidator<CreateRideCommand>
{
    IUnitOfWork _unitOfWork;
    public CreateRideCommandValidator(IUnitOfWork unitOfWork, IStringLocalizer<CreateRideCommand> localizer)
    {
        _unitOfWork = unitOfWork;

        RuleFor(x => x.Departure).NotEmpty().WithMessage(localizer["fieldIsRequired", "Departure"]);
        RuleFor(x => x.Arrival).NotEmpty().WithMessage(localizer["fieldIsRequired", "Arrival"]);
        RuleFor(x => x.DepartureTime).NotEmpty().WithMessage(localizer["fieldIsRequired", "DepartureTime"]);
        RuleFor(x => x.PersonCapacity).NotEmpty().WithMessage(localizer["fieldIsRequired", "PersonCapacity"]);
        RuleFor(x => x.Price).NotEmpty().WithMessage(localizer["fieldIsRequired", "Price"]);

        //.MustAsync(BeUniqueName).WithMessage(localizer["alreadyExists", "RideName"])
        //.Must(ValidationHelper.BeLettersAndDigitsOnly).WithMessage(localizer["isNotValid", "RideName"]);
    }

    //private async Task<bool> BeUniqueName(string name, CancellationToken cancellationToken)
    //{
    //    return await _unitOfWork.Rides.GetAll()
    //        .AllAsync(l => l.Name != name, cancellationToken);
    //}
}