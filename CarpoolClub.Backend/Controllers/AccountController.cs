namespace CarpoolClub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;
    private readonly IHttpContextAccessor _contextAccessor;

    // Constructor to inject dependencies
    public AccountController(IMediator mediator, IConfiguration configuration, IHttpContextAccessor contextAccessor)
    {
        _mediator = mediator;
        _configuration = configuration;
        _contextAccessor = contextAccessor;
    }

    // Endpoint for user registration
    [HttpPost("signup")]
    public async Task<ActionResult<UserDto>> SignUp(CreateUserCommand command)
    {
        var user = await _mediator.Send(command);
        return Ok(user);
    }

    // Endpoint for user login
    [HttpPost("login")]
    public async Task<ActionResult<string>> Login([FromBody] GetUserByLoginQuery query)
    {
        var user = await _mediator.Send(query);

        // Handle unsuccessful login
        if (user == null)
            return Unauthorized("Invalid Email or Password");

        // Generate and set JWT token as a cookie for successful login
        var token = GenerateToken(user);
        Response.Cookies.Append("Access-Token", token, new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.None,
            Expires = DateTime.UtcNow.AddHours(5),
            IsEssential = true,
            Secure = true
        });

        // Return user information in the response
        return Ok(new CurrentUserDto(user.Id.ToString(), user.SettingId.ToString(), user.Name, user.EmailAddress, user.PhoneNumber));
    }

    // Endpoint for user logout
    [HttpPost("logout")]
    [Authorize]
    public ActionResult Logout()
    {
        // Remove the Access-Token cookie on logout
        Response.Cookies.Delete("Access-Token", new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.None,
            Expires = DateTime.UtcNow.AddMinutes(60),
            IsEssential = true,
            Secure = true
        });

        // Return success response
        return Ok();
    }

    // Endpoint to retrieve current user information
    [HttpGet("get-current-user")]
    [Authorize]
    public ActionResult<CurrentUserDto> GetCurrentUser()
    {
        // Retrieve user information from the current HttpContext User
        var userId = _contextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var settingId = _contextAccessor.HttpContext.User.FindFirstValue(CustomClaims.SettingId);
        var name = _contextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Name);
        var email = _contextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Email);
        var phoneNumber = _contextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.MobilePhone);

        // Return current user information in the response
        return Ok(new CurrentUserDto(userId, settingId, name, email, phoneNumber));
    }

    // Method to generate JWT token based on user information
    private string GenerateToken(UserDto user)
    {
        var claims = new List<Claim>
        {
            // Claims for user identity
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(CustomClaims.SettingId, user.SettingId.ToString()),
            new Claim(ClaimTypes.Name, user.Name.ToString()),
            new Claim(ClaimTypes.Email, user.EmailAddress.ToString()),
            new Claim(ClaimTypes.MobilePhone, user.PhoneNumber.ToString())
        };

        // Configure JWT token descriptor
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

        // Create and write JWT token
        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
