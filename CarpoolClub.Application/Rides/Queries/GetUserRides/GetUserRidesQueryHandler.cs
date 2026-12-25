namespace CarpoolClub.Application.Rides.Queries.GetUserRides
{
    public class GetUserRidesQueryHandler : IRequestHandler<GetUserRidesQuery, List<UserRideDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;

        public GetUserRidesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _currentUserService = currentUserService;
        }

        public async Task<List<UserRideDto>> Handle(GetUserRidesQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.Id;

            var rideIds = await _unitOfWork.BookedRides.GetAll().AsNoTracking()
                .Where(x => x.UserId == userId)
                .Select(x => x.RideId)
                .ToListAsync(cancellationToken);

            var rides = await _unitOfWork.Rides.GetAll().AsNoTracking()
                .Where(x => rideIds.Contains(x.Id))
                .ProjectToListAsync<UserRideDto>(_mapper.ConfigurationProvider);

            return rides;
        }
    }
}
