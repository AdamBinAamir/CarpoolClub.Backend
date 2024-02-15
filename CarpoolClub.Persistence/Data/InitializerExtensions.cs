namespace CarpoolClub.Persistence.Data;
public static class InitializerExtensions
{
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var initializer = scope.ServiceProvider.GetRequiredService<ApplicationDbContextInitializer>();

        await initializer.InitializeAsync();
        await initializer.SeedAsync();
    }
}

public class ApplicationDbContextInitializer
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public ApplicationDbContextInitializer(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task InitializeAsync()
    {
        try
        {
            await _context.Database.MigrateAsync();
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task SeedAsync()
    {
        var seededLocations = new List<Location>();

        try
        {

            if (!await _context.Locations.AnyAsync())
            {
                var locationsJson = await File.ReadAllTextAsync(Path.Combine(_environment.ContentRootPath, "StaticFiles/Locations.json"));
                var locationsData = System.Text.Json.JsonSerializer.Deserialize<List<string>>(locationsJson);
                if (locationsData != null)
                {
                    var locations = locationsData.Select(segment => new Location
                    {
                        Name = segment
                    }).ToList();
                    await _context.Locations.AddRangeAsync(locations);
                    seededLocations.AddRange(locations);
                }
            }

            if (!await _context.Users.AnyAsync())
            {
                var user1 = new User
                {
                    Name = "Alice Johnson",
                    EmailAddress = "alice@example.com",
                    PhoneNumber = "031243611111",
                    UserName = "alice@example.com",
                    Password = "***REMOVED***"
                };

                var user2 = new User
                {
                    Name = "Bob Smith",
                    EmailAddress = "bob@example.com",
                    PhoneNumber = "031612345678",
                    UserName = "bob@example.com",
                    Password = "***REMOVED***"
                };

                var user3 = new User
                {
                    Name = "Charlie Brown",
                    EmailAddress = "charlie@example.com",
                    PhoneNumber = "031612345679",
                    UserName = "charlie@example.com",
                    Password = "***REMOVED***"
                };

                await _context.Users.AddRangeAsync(user1, user2, user3);
            }

            await _context.SaveChangesAsync();
        }
        catch (Exception e)
        {
            throw;
        }
    }
}

public class ExpertiseSubexpertise
{
    [JsonPropertyName("expertise")]
    public string Expertise { get; set; }

    [JsonPropertyName("subExpertise")]
    public List<string> SubExpertise { get; set; }
}

public class ExpertiseData
{
    public List<ExpertiseSubexpertise> ExpertiseSubexpertise { get; set; }
}