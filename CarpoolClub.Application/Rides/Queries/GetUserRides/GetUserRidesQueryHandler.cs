namespace CarpoolClub.Application.Rides.Queries.GetUserRides
{
    public class GetUserRidesQueryHandler : IRequestHandler<GetUserRidesQuery, List<RideDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetUserRidesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<RideDto>> Handle(GetUserRidesQuery request, CancellationToken cancellationToken)
        {
            var userRides = await _unitOfWork.BookedRides.GetAll().AsNoTracking()
                .Where(x => x.UserId == request.userId)
                .ToListAsync();

            var rideIds = userRides.Select(ride => ride.RideId).ToList();

            var rides = await _unitOfWork.Rides.GetAll().AsNoTracking()
                .Where(x => x.DepartureTime > DateTime.Now && x.PersonCapacity > 0)
                .Where(x => rideIds.Contains(x.Id))
                .ProjectToListAsync<RideDto>(_mapper.ConfigurationProvider);

            return rides;
        }
    }
}