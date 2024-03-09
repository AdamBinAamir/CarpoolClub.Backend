namespace CarpoolClub.Application.Rides.Queries.GetUserRides
{
    // Handler for processing GetUserRidesQuery
    public class GetUserRidesQueryHandler : IRequestHandler<GetUserRidesQuery, List<UserRideDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        // Constructor to inject dependencies
        public GetUserRidesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // Implementation of the Handle method to process the query
        public async Task<List<UserRideDto>> Handle(GetUserRidesQuery request, CancellationToken cancellationToken)
        {
            // Retrieve booked rides for the user from the repository through the Unit of Work
            var userRides = await _unitOfWork.BookedRides
                .GetAll()
                .AsNoTracking()
                .Where(x => x.UserId == request.userId)
                .ToListAsync();

            // Extract the ride IDs from the booked rides
            var rideIds = userRides.Select(ride => ride.RideId).ToList();

            // Retrieve the rides associated with the extracted ride IDs
            var rides = await _unitOfWork.Rides
                .GetAll()
                .AsNoTracking()
                .Where(x => rideIds.Contains(x.Id))
                .ProjectToListAsync<UserRideDto>(_mapper.ConfigurationProvider);

            return rides;
        }
    }
}
