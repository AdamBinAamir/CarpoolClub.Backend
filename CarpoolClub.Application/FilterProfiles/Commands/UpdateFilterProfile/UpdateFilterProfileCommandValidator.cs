namespace CarpoolClub.Application.FilterProfiles.Commands.UpdateFilterProfile;
public class UpdateFilterProfileCommandValidator : AbstractValidator<UpdateFilterProfileCommand>
{
    public UpdateFilterProfileCommandValidator(IStringLocalizer<UpdateFilterProfileCommand> localizer)
    {
        RuleFor(x => x.Filters)
               .Must(BeAtLeastOneFilterPropertyNotNull)
               .WithMessage(localizer["atLeastOneFilterSelected"]);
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
}
