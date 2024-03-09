namespace CarpoolClub.Application.Rides.Commands.BookRide;

// Handler for processing BookRideCommand
public class BookRideCommandHandler : IRequestHandler<BookRideCommand, RideDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    // Constructor to inject dependencies
    public BookRideCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    // Implementation of the Handle method to process the command
    public async Task<RideDto> Handle(BookRideCommand request, CancellationToken cancellationToken)
    {
        // Retrieve the ride to be booked from the repository through the Unit of Work
        var ride = await _unitOfWork.Rides
            .GetAll()
            .SingleOrDefaultAsync(user => user.Id == request.Id);

        // Check if the ride is not found
        if (ride == null)
            throw new NotFoundException($"Ride entity Not Found {request.Id}");

        // Check if the ride has no available capacity
        if (ride.PersonCapacity == 0)
            throw new NotFoundException($"Ride entity Not Found {request.Id}");

        // Decrement the ride's available capacity
        ride.PersonCapacity = ride.PersonCapacity - 1;

        // Create a new booked ride entity
        var bookedRide = new BookedRide
        {
            UserId = _currentUserService.Id,
            RideId = ride.Id,
        };

        // Save the booked ride entity to the repository through the Unit of Work
        await _unitOfWork.BookedRides.CreateAsync(bookedRide);

        // Update the ride entity with the decremented capacity
        _unitOfWork.Rides.Update(ride);

        // Complete the Unit of Work to persist changes
        await _unitOfWork.CompleteAsync();

        // Map the updated ride entity to a RideDto and return it
        return _mapper.Map<RideDto>(ride);
    }
}
