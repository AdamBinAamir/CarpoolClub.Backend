namespace CarpoolClub.Application.Rides.Queries.GetAllRides;
public class GetAllRidesQueryHandler : IRequestHandler<GetAllRidesQuery, List<RideDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllRidesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<RideDto>> Handle(GetAllRidesQuery request, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Rides.GetAll().Where(x => x.DepartureTime > DateTime.UtcNow)
            .ProjectToListAsync<RideDto>(_mapper.ConfigurationProvider);
    }
}
