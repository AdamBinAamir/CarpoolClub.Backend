namespace CarpoolClub.API.Controllers;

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

    [HttpGet("get-all")]
    public async Task<ActionResult<List<RideDto>>> GetAll()
    {
        var rides = await _mediator.Send(new GetAllRidesQuery());
        return Ok(rides);
    }
}
