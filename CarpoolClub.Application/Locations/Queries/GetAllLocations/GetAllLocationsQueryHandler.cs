namespace CarpoolClub.Application.Locations.Queries.GetAllLocations;

// Handler for processing GetAllLocationsQuery
public class GetAllLocationsQueryHandler : IRequestHandler<GetAllLocationsQuery, List<LocationDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    // Constructor to inject dependencies
    public GetAllLocationsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // Implementation of the Handle method to process the query
    public async Task<List<LocationDto>> Handle(GetAllLocationsQuery request, CancellationToken cancellationToken)
    {
        // Retrieve all locations from the repository through the Unit of Work
        // and project them to LocationDto using AutoMapper
        return await _unitOfWork.Locations
            .GetAll()
            .ProjectToListAsync<LocationDto>(_mapper.ConfigurationProvider);
    }
}
