var builder = WebApplication.CreateBuilder(args);
const string DefaultCorsPolicyName = "Default";


builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
ConfigureCors(builder);
ConfigureAuthentication(builder);
builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplicationInsightsTelemetry();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

var app = builder.Build();
await app.InitializeDatabaseAsync();
if (IsSwaggerEnabled(app))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseRequestLocalization();
app.UseCookiePolicy();
app.UseCors(DefaultCorsPolicyName);
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.MapControllers();

app.Run();

void ConfigureAuthentication(WebApplicationBuilder builder)
{
    builder.Services.AddAuthentication(authOptions =>
    {
        authOptions.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        authOptions.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
        .AddCookie(cookieOptions =>
        {
            cookieOptions.Cookie.Name = "X-Access-Token";
            cookieOptions.Events.OnRedirectToLogin = context =>
            {
                context.Response.StatusCode = 401;
                return Task.CompletedTask;
            };
        })
        .AddJwtBearer(options =>
        {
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
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    if (context.Request.Cookies.ContainsKey("X-Access-Token"))
                    {
                        context.Token = context.Request.Cookies["X-Access-Token"];
                    }
                    return Task.CompletedTask;
                }
            };
        });
}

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

bool IsSwaggerEnabled(WebApplication app)
{
    return app.Environment.IsDevelopment();
}
