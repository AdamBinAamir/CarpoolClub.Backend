using CarpoolClub.API.Constants;
using CarpoolClub.Application.Users.Commands.CreateUser;

namespace CarpoolClub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;
    private readonly IHttpContextAccessor _contextAccessor;
    public AccountController(IMediator mediator, IConfiguration configuration, IHttpContextAccessor contextAccessor)
    {
        _mediator = mediator;
        _configuration = configuration;
        _contextAccessor = contextAccessor;
    }

    [HttpPost("signup")]
    public async Task<ActionResult<UserDto>> SignUp(CreateUserCommand command)
    {
        var user = await _mediator.Send(command);
        return Ok(user);
    }

    [HttpPost("login")]
    public async Task<ActionResult<string>> Login([FromBody] GetUserByLoginQuery query)
    {
        var user = await _mediator.Send(query);
        
        if (user == null)
            return Unauthorized("Invalid Email or Password");

        var token = GenerateToken(user);
        Response.Cookies.Append("Access-Token", token, new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.None,
            Expires = DateTime.UtcNow.AddHours(5),
            IsEssential = true,
            Secure = true
        });

        return Ok(new CurrentUserDto(user.Id.ToString(), user.SettingId.ToString(), user.Name, user.EmailAddress, user.PhoneNumber));
    }

    [HttpPost("logout")]
    [Authorize]
    public ActionResult Logout()
    {
        Response.Cookies.Delete("Access-Token", new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.None,
            Expires = DateTime.UtcNow.AddMinutes(60),
            IsEssential = true,
            Secure = true
        });

        return Ok();
    }

    [HttpGet("get-current-user")]
    [Authorize]
    public ActionResult<CurrentUserDto> GetCurrentUser()
    {
        var userId = _contextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var settingId = _contextAccessor.HttpContext.User.FindFirstValue(CustomClaims.SettingId);
        var name = _contextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Name);
        var email = _contextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Email);
        var phoneNumber = _contextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.MobilePhone);

        return Ok(new CurrentUserDto(userId, settingId, name, email, phoneNumber));
    }

    private string GenerateToken(UserDto user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(CustomClaims.SettingId, user.SettingId.ToString()),
            new Claim(ClaimTypes.Name, user.Name.ToString()),
            new Claim(ClaimTypes.Email, user.EmailAddress.ToString()),
            new Claim(ClaimTypes.MobilePhone, user.PhoneNumber.ToString())
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Audience = _configuration["JwtConfiguration:ValidAudience"],
            Issuer = _configuration["JwtConfiguration:ValidIssuer"],
            IssuedAt = DateTime.UtcNow,
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(60),
            NotBefore = DateTime.UtcNow,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtConfiguration:SecretKey"])),
                SecurityAlgorithms.HmacSha256Signature)
        };
        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
