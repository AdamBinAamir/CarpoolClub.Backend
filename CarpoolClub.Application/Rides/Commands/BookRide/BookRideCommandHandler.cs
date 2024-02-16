namespace CarpoolClub.Application.Rides.Commands.BookRide;
public class BookRideCommandHandler : IRequestHandler<BookRideCommand, RideDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly IStringLocalizer<BookRideCommand> _stringLocalizer;
    public BookRideCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService, IStringLocalizer<BookRideCommand> stringLocalizer)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
        _stringLocalizer = stringLocalizer;
    }
    public async Task<RideDto> Handle(BookRideCommand request, CancellationToken cancellationToken)
    {
        var ride = await _unitOfWork.Rides.GetAll().SingleOrDefaultAsync(user => user.Id == request.Id);

        if (ride == null)
            throw new NotFoundException(_stringLocalizer["entityNotFound", "Ride", request.Id.ToString()]);

        if (ride.PersonCapacity == 0)
            throw new NotFoundException(_stringLocalizer["entityNotFound", "Ride", request.Id.ToString()]);

        ride.PersonCapacity = ride.PersonCapacity - 1;

        var bookedRide = new BookedRide
        {
            UserId = _currentUserService.Id,
            RideId = ride.Id,
        };

        await _unitOfWork.BookedRides.CreateAsync(bookedRide);

        _unitOfWork.Rides.Update(ride);
        await _unitOfWork.CompleteAsync();

        return _mapper.Map<RideDto>(ride);
    }
}
