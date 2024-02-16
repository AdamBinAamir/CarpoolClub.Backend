using CarpoolClub.Application.Settings;
using CarpoolClub.Application.Settings.Commands.CreateSetting;
using CarpoolClub.Application.Settings.Commands.UpdateSetting;
using CarpoolClub.Application.Settings.Queries.GetSetting;

namespace CarpoolClub.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class SettingController : ControllerBase
{
    private readonly IMediator _mediator;
    public SettingController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("create")]
    public async Task<ActionResult<SettingDto>> Create(CreateSettingCommand command)
    {
        var setting = await _mediator.Send(command);
        return Ok(setting);
    }

    [HttpPost("update")]
    public async Task<ActionResult<SettingDto>> Update(UpdateSettingCommand command)
    {
        var setting = await _mediator.Send(command);
        return Ok(setting);
    }

    [HttpGet("get")]
    public async Task<ActionResult<SettingDto>> Get([FromQuery] GetSettingQuery query)
    {
        var setting = await _mediator.Send(query);
        return Ok(setting);
    }
    //[HttpGet("get-all")]
    //public async Task<ActionResult<List<SettingDto>>> GetAll()
    //{
    //    var rides = await _mediator.Send(new GetAllSettingsQuery());
    //    return Ok(rides);
    //}
}
