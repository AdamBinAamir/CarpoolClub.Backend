var builder = WebApplication.CreateBuilder(args);

const string DefaultCorsPolicyName = "Default";

// Add necessary services to the DI container
builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

// Configure CORS
ConfigureCors(builder);

// Configure authentication and authorization
ConfigureAuthentication(builder);
builder.Services.AddAuthorization();

// Configure Swagger documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplicationInsightsTelemetry();

// Configure API behavior options
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

var app = builder.Build();
await app.InitializeDatabaseAsync();

// Configure and enable Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Configure request localization, cookie policy, CORS, HTTPS redirection, authentication, authorization, exception handling, and map controllers
app.UseRequestLocalization();
app.UseCookiePolicy();
app.UseCors(DefaultCorsPolicyName);
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.MapControllers();

// Start the application
app.Run();

// Authentication configuration method
void ConfigureAuthentication(WebApplicationBuilder builder)
{
    builder.Services.AddAuthentication(authOptions =>
    {
        authOptions.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        authOptions.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddCookie(cookieOptions =>
    {
        cookieOptions.Cookie.Name = "Access-Token";
        cookieOptions.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = 401;
            return Task.CompletedTask;
        };
    })
    .AddJwtBearer(options =>
    {
        // Configure JWT bearer options
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidAudience = builder.Configuration["JwtConfiguration:ValidAudience"],
            ValidIssuer = builder.Configuration["JwtConfiguration:ValidIssuer"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtConfiguration:SecretKey"])),
            ClockSkew = TimeSpan.Zero
        };

        // Handle token retrieval from cookies
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (context.Request.Cookies.ContainsKey("Access-Token"))
                {
                    context.Token = context.Request.Cookies["Access-Token"];
                }
                return Task.CompletedTask;
            }
        };
    });
}

// CORS configuration method
void ConfigureCors(WebApplicationBuilder builder)
{
    var allowedCors = builder.Configuration["CorsOrigins"];
    builder.Services.AddCors(options =>
    {
        options.AddPolicy(DefaultCorsPolicyName, options =>
        {
            options
                .WithOrigins(
                    allowedCors
                        .Split(",", StringSplitOptions.RemoveEmptyEntries)
                        .ToArray()
                )
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
    });
}
