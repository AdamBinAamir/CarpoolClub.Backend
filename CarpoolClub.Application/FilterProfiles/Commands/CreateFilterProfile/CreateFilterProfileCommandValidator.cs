namespace CarpoolClub.Application.FilterProfiles.Commands.CreateFilterProfile;
public class CreateFilterProfileCommandValidator : AbstractValidator<CreateFilterProfileCommand>
{
    IUnitOfWork _unitOfWork;
    ICurrentUserService _currentUserService;
    public CreateFilterProfileCommandValidator(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IStringLocalizer<CreateFilterProfileCommand> localizer)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;

        RuleFor(x => x.Name).NotEmpty().WithMessage(localizer["fieldIsRequired", "FilterProfileName"])
            .MustAsync(BeUniqueName).WithMessage(localizer["alreadyExists", "FilterProfileName"])
            .MinimumLength(6).WithMessage(localizer["shouldHaveMinCharacters", "FilterProfileName", "6"])
            .MaximumLength(20).WithMessage(localizer["shouldHaveMaxCharacters", "FilterProfileName", "20"])
            .Must(ValidationHelper.BeLettersAndDigitsOnly).WithMessage(localizer["isNotValid", "FilterProfileName"]);
        
        RuleFor(x => x.Filters)
               .Must(BeAtLeastOneFilterPropertyNotNull)
               .WithMessage(localizer["atLeastOneFilterSelected"]);
        
        RuleFor(x => x.Filters)
              .Must(BeUniqueFilter)
              .WithMessage(localizer["filterExist"]);

        RuleFor(x => x)
               .MustAsync(BeLessThanTen).WithMessage(localizer["filterProfileLimit"]);
    }

    private async Task<bool> BeUniqueName(string name, CancellationToken cancellationToken)
    {
        return !await _unitOfWork.FilterProfiles.GetAll()
            .Where(x => x.UserId == _currentUserService.Id)
            .AnyAsync(l => l.Name == name, cancellationToken);
    }
    private bool BeAtLeastOneFilterPropertyNotNull(CreateFilterCommand filter)
    {
        return filter.Expertise.Any() ||
               filter.SubExpertise.Any() ||
               filter.Brands.Any() ||
               filter.CustomerSegments.Any() ||
               filter.Customers.Any() ||
               filter.Cities.Any() ||
               filter.WorthStart != null ||
               filter.WorthEnd != null ||
               filter.DistanceStart != null ||
               filter.DistanceEnd != null;
    }

    private bool BeUniqueFilter(CreateFilterCommand filter)
    {
        var filters = _unitOfWork.FilterProfiles.GetAll()
            .Where(x => x.UserId == _currentUserService.Id)
            .AsEnumerable();

        return !filters.Any
            (x =>
                x.Filters.Expertise.SequenceEqual(filter.Expertise) &&
                x.Filters.SubExpertise.SequenceEqual(filter.SubExpertise) &&
                x.Filters.Brands.SequenceEqual(filter.Brands) &&
                x.Filters.Cities.SequenceEqual(filter.Cities) &&
                x.Filters.Customers.SequenceEqual(filter.Customers) &&
                x.Filters.CustomerSegments.SequenceEqual(filter.CustomerSegments) &&
                x.Filters.WorthStart == filter.WorthStart &&
                x.Filters.WorthEnd == filter.WorthEnd &&
                x.Filters.DistanceStart == filter.DistanceStart &&
                x.Filters.DistanceEnd == filter.DistanceEnd
            );
    }
    private async Task<bool> BeLessThanTen(CreateFilterProfileCommand createFilterProfileCommand, CancellationToken cancellationToken)
    {
        var filters = await _unitOfWork.FilterProfiles.GetAll()
            .Where(x => x.UserId == _currentUserService.Id).CountAsync(cancellationToken);

        return !(filters >= 10);
    }
}