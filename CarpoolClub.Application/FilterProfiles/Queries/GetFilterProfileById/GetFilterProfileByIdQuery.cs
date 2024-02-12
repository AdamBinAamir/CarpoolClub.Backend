namespace CarpoolClub.Application.FilterProfiles.Queries.GetFilterProfileById;
public class GetFilterProfileByIdQuery : IRequest<UserFiltersDto>
{
    public Guid Id { get; set; }
}
