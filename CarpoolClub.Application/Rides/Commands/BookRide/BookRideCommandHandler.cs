namespace CarpoolClub.Application.Rides.Commands.BookRide;
public class BookRideCommandHandler : IRequestHandler<BookRideCommand, RideDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public BookRideCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<RideDto> Handle(BookRideCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.Id;

        var ride = await _unitOfWork.Rides.GetAll()
            .SingleOrDefaultAsync(r => r.Id == request.Id, cancellationToken);

        if (ride == null)
            throw new NotFoundException($"Ride entity Not Found {request.Id}");

        if (ride.CreatedBy == userId)
            throw new ValidationException("You cannot book your own ride.");

        if (ride.DepartureTime <= DateTime.UtcNow)
            throw new ValidationException("This ride has already departed.");

        if (ride.PersonCapacity <= 0)
            throw new ConflictException("No seats left on this ride.");

        var alreadyBooked = await _unitOfWork.BookedRides.GetAll()
            .AnyAsync(b => b.RideId == ride.Id && b.UserId == userId, cancellationToken);

        if (alreadyBooked)
            throw new ConflictException("You have already booked this ride.");

        ride.PersonCapacity -= 1;

        var bookedRide = new BookedRide
        {
            UserId = userId,
            RideId = ride.Id,
        };

        await _unitOfWork.BookedRides.CreateAsync(bookedRide);
        _unitOfWork.Rides.Update(ride);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return _mapper.Map<RideDto>(ride);
    }
}
