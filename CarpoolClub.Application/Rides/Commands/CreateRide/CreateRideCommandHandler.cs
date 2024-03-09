namespace CarpoolClub.Application.Rides.Commands.CreateRide;

// Handler for processing CreateRideCommand
public class CreateRideCommandHandler : IRequestHandler<CreateRideCommand, RideDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    // Constructor to inject dependencies
    public CreateRideCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // Implementation of the Handle method to process the command
    public async Task<RideDto> Handle(CreateRideCommand request, CancellationToken cancellationToken)
    {
        // Map the CreateRideCommand to a Ride entity using AutoMapper
        var ride = _mapper.Map<Ride>(request);

        // Save the newly created ride entity to the repository through the Unit of Work
        await _unitOfWork.Rides.CreateAsync(ride);

        // Complete the Unit of Work to persist changes
        await _unitOfWork.CompleteAsync();

        // Map the saved ride entity to a RideDto and return it
        return _mapper.Map<RideDto>(ride);
    }
}
