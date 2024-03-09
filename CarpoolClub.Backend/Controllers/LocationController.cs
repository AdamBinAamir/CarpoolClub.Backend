namespace CarpoolClub.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class LocationController : ControllerBase
{
    private readonly IMediator _mediator;

    // Constructor to inject dependencies
    public LocationController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // Endpoint to retrieve all locations
    [HttpGet("get-all")]
    public async Task<ActionResult<List<LocationDto>>> GetAll()
    {
        // Send a query to retrieve all locations through the mediator
        var locations = await _mediator.Send(new GetAllLocationsQuery());

        // Return the list of locations in the response
        return Ok(locations);
    }
}
