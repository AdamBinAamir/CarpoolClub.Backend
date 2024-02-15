namespace CarpoolClub.Application.Rides.Queries.GetFilteredRides
{
    public class GetFilteredRidesQueryHandler : IRequestHandler<GetFilteredRidesQuery, List<RideDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetFilteredRidesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<RideDto>> Handle(GetFilteredRidesQuery request, CancellationToken cancellationToken)
        {

            var filteredUserOpportunities = await _unitOfWork.Rides.GetAll().AsNoTracking()

                .Where(x => x.DepartureTime > DateTime.Now && x.PersonCapacity > 0)

                .WhereIf(request.Departure != null, x => x.Departure == request.Departure)

                .WhereIf(request.Arrival != null, x => x.Arrival == request.Arrival)

                .WhereIf(request.DepartureTime != null, x => x.DepartureTime == request.DepartureTime)

                .OrderByDescending(x => x.DepartureTime)

                .ProjectToListAsync<RideDto>(_mapper.ConfigurationProvider);

            return filteredUserOpportunities;
        }
    }
}