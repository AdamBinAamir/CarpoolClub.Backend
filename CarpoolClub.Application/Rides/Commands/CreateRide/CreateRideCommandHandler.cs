namespace CarpoolClub.Application.Roles.Commands.CreateRole;
public class CreateRideCommandHandler : IRequestHandler<CreateRideCommand, RideDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateRideCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork= unitOfWork;
        _mapper = mapper;
    }
    public async Task<RideDto> Handle(CreateRideCommand request, CancellationToken cancellationToken)
    {
        var ride = _mapper.Map<Ride>(request);

        await _unitOfWork.Rides.CreateAsync(ride);
        await _unitOfWork.CompleteAsync();

        return _mapper.Map<RideDto>(ride);
    }
}
