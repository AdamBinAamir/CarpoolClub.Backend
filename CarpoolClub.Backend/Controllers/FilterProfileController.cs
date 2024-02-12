namespace CarpoolClub.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class FilterProfileController : ControllerBase
{
    private readonly IMediator _mediator;
    public FilterProfileController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("create")]
    public async Task<ActionResult<FilterProfileDto>> Create(CreateFilterProfileCommand command)
    {
        var filterProfile = await _mediator.Send(command);
        return Ok(filterProfile);
    }

    [HttpPut("update")]
    public async Task<ActionResult<FilterProfileDto>> Update(UpdateFilterProfileCommand command)
    {
        var filterProfile = await _mediator.Send(command);
        return Ok(filterProfile);
    }

    [HttpGet("get-all")]
    public async Task<ActionResult<List<UserFiltersDto>>> GetAll()
    {
        var userFilters = await _mediator.Send(new GetAllFilterProfilesQuery());
        return Ok(userFilters);
    }

    [HttpGet("get")]
    public async Task<ActionResult<UserFiltersDto>> Get([FromQuery] GetFilterProfileByIdQuery query)
    {
        var filterProfile = await _mediator.Send(query);
        return Ok(filterProfile);
    }
}
