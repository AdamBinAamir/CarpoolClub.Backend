using CarpoolClub.Application.Rides.Commands.CancelBooking;
﻿namespace CarpoolClub.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class RideController : ControllerBase
{
    private readonly IMediator _mediator;
    public RideController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("create")]
    public async Task<ActionResult<RideDto>> Create(CreateRideCommand command)
    {
        var ride = await _mediator.Send(command);
        return Ok(ride);
    }

    [HttpPost("book")]
    public async Task<ActionResult<RideDto>> Book(BookRideCommand command)
    {
        var ride = await _mediator.Send(command);
        return Ok(ride);
    }

    [HttpPost("cancel-booking")]
    public async Task<ActionResult<RideDto>> CancelBooking(CancelBookingCommand command)
    {
        var ride = await _mediator.Send(command);
        return Ok(ride);
    }

    [HttpGet("get-all")]
    public async Task<ActionResult<List<RideDto>>> GetAll()
    {
        var rides = await _mediator.Send(new GetAllRidesQuery());
        return Ok(rides);
    }

    [HttpPost("get-filtered")]
    public async Task<ActionResult<List<RideDto>>> GetFiltered(GetFilteredRidesQuery query)
    {
        var rides = await _mediator.Send(query);
        return Ok(rides);
    }

    [HttpPost("get-user-rides")]
    public async Task<ActionResult<List<UserRideDto>>> GetUserRides(GetUserRidesQuery query)
    {
        var rides = await _mediator.Send(query);
        return Ok(rides);
    }
}
