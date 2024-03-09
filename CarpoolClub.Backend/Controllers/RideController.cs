namespace CarpoolClub.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class RideController : ControllerBase
{
    private readonly IMediator _mediator;

    // Constructor to inject dependencies
    public RideController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // Endpoint to create a new ride
    [HttpPost("create")]
    public async Task<ActionResult<RideDto>> Create(CreateRideCommand command)
    {
        // Send a command to create a ride through the mediator
        var ride = await _mediator.Send(command);

        // Return the created ride in the response
        return Ok(ride);
    }

    // Endpoint to book a ride
    [HttpPost("book")]
    public async Task<ActionResult<RideDto>> Book(BookRideCommand command)
    {
        // Send a command to book a ride through the mediator
        var ride = await _mediator.Send(command);

        // Return the booked ride in the response
        return Ok(ride);
    }

    // Endpoint to retrieve all rides
    [HttpGet("get-all")]
    public async Task<ActionResult<List<RideDto>>> GetAll()
    {
        // Send a query to retrieve all rides through the mediator
        var rides = await _mediator.Send(new GetAllRidesQuery());

        // Return the list of rides in the response
        return Ok(rides);
    }

    // Endpoint to retrieve filtered rides based on a query
    [HttpPost("get-filtered")]
    public async Task<ActionResult<List<RideDto>>> GetFiltered(GetFilteredRidesQuery query)
    {
        // Send a query to retrieve filtered rides through the mediator
        var rides = await _mediator.Send(query);

        // Return the list of filtered rides in the response
        return Ok(rides);
    }

    // Endpoint to retrieve rides for a specific user
    [HttpPost("get-user-rides")]
    public async Task<ActionResult<List<UserRideDto>>> GetUserRides(GetUserRidesQuery query)
    {
        // Send a query to retrieve rides for a specific user through the mediator
        var rides = await _mediator.Send(query);

        // Return the list of user rides in the response
        return Ok(rides);
    }
}
