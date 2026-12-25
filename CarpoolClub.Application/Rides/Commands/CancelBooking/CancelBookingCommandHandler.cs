namespace CarpoolClub.Application.Rides.Commands.CancelBooking;
public class CancelBookingCommandHandler : IRequestHandler<CancelBookingCommand, RideDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CancelBookingCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<RideDto> Handle(CancelBookingCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.Id;

        var booking = await _unitOfWork.BookedRides.GetAll()
            .SingleOrDefaultAsync(b => b.RideId == request.RideId && b.UserId == userId, cancellationToken);

        if (booking == null)
            throw new NotFoundException($"No booking found for ride {request.RideId}");

        var ride = await _unitOfWork.Rides.GetAll()
            .SingleOrDefaultAsync(r => r.Id == request.RideId, cancellationToken);

        if (ride == null)
            throw new NotFoundException($"Ride entity Not Found {request.RideId}");

        if (ride.DepartureTime <= DateTime.UtcNow)
            throw new ValidationException("A booking cannot be cancelled after the ride has departed.");

        ride.PersonCapacity += 1;

        _unitOfWork.BookedRides.Delete(booking);
        _unitOfWork.Rides.Update(ride);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return _mapper.Map<RideDto>(ride);
    }
}
