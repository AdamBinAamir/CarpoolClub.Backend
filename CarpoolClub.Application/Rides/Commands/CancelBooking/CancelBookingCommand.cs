namespace CarpoolClub.Application.Rides.Commands.CancelBooking;
public class CancelBookingCommand : IRequest<RideDto>
{
    public Guid RideId { get; set; }
}
