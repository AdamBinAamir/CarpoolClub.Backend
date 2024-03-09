namespace CarpoolClub.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class SettingController : ControllerBase
{
    private readonly IMediator _mediator;

    // Constructor to inject dependencies
    public SettingController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // Endpoint to create a new setting
    [HttpPost("create")]
    public async Task<ActionResult<SettingDto>> Create(CreateSettingCommand command)
    {
        // Send a command to create a setting through the mediator
        var setting = await _mediator.Send(command);

        // Return the created setting in the response
        return Ok(setting);
    }

    // Endpoint to update an existing setting
    [HttpPost("update")]
    public async Task<ActionResult<SettingDto>> Update(UpdateSettingCommand command)
    {
        // Send a command to update a setting through the mediator
        var setting = await _mediator.Send(command);

        // Return the updated setting in the response
        return Ok(setting);
    }

    // Endpoint to retrieve a specific setting
    [HttpGet("get")]
    public async Task<ActionResult<SettingDto>> Get([FromQuery] GetSettingQuery query)
    {
        // Send a query to retrieve a setting through the mediator
        var setting = await _mediator.Send(query);

        // Return the retrieved setting in the response
        return Ok(setting);
    }
}
