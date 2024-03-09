namespace CarpoolClub.Application.Rides.Queries.GetAllRides;

// Handler for processing GetAllRidesQuery
public class GetAllRidesQueryHandler : IRequestHandler<GetAllRidesQuery, List<RideDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    // Constructor to inject dependencies
    public GetAllRidesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // Implementation of the Handle method to process the query
    public async Task<List<RideDto>> Handle(GetAllRidesQuery request, CancellationToken cancellationToken)
    {
        // Retrieve all rides from the repository through the Unit of Work
        // and project them to RideDto using AutoMapper
        return await _unitOfWork.Rides
            .GetAll()
            .ProjectToListAsync<RideDto>(_mapper.ConfigurationProvider);
    }
}
