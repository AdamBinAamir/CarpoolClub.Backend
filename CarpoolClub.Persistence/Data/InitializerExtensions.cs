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
        //var seededExpertise = new List<Experty>();
        //var seededCustomerSegments = new List<CustomerSegment>();

        //try
        //{
        //    if (!await _context.Experties.AnyAsync())
        //    {
        //        var expertiseJson = await File.ReadAllTextAsync(Path.Combine(_environment.ContentRootPath, "StaticFiles/Expertise.json"));
        //        var expertiseData = System.Text.Json.JsonSerializer.Deserialize<ExpertiseData>(expertiseJson);
        //        if (expertiseData != null)
        //        {
        //            var expertise = expertiseData.ExpertiseSubexpertise
        //                .Select(experty => new Experty
        //                {
        //                    Name = experty.Expertise,
        //                    SubExperties = experty.SubExpertise
        //                    .Select(subExperty => new SubExperty
        //                    {
        //                        Name = subExperty
        //                    }).ToList()
        //                }).ToList();
        //            await _context.Experties.AddRangeAsync(expertise);
        //            seededExpertise.AddRange(expertise);
        //        }
        //    }

        //    if (!await _context.CustomerSegments.AnyAsync())
        //    {
        //        var customerSegmentsJson = await File.ReadAllTextAsync(Path.Combine(_environment.ContentRootPath, "StaticFiles/CustomerSegments.json"));
        //        var customerSegmentsData = System.Text.Json.JsonSerializer.Deserialize<List<string>>(customerSegmentsJson);
        //        if (customerSegmentsData != null)
        //        {
        //            var customerSegments = customerSegmentsData.Select(segment => new CustomerSegment
        //            {
        //                Name = segment
        //            }).ToList();
        //            await _context.CustomerSegments.AddRangeAsync(customerSegments);
        //            seededCustomerSegments.AddRange(customerSegments);
        //        }
        //    }

        //    if (!await _context.Companies.AnyAsync())
        //    {
        //        if (!seededExpertise.Any())
        //            seededExpertise = await _context.Experties
        //                .Include(x => x.SubExperties)
        //                .ToListAsync();

        //        if (!seededCustomerSegments.Any())
        //            seededCustomerSegments = await _context.CustomerSegments.ToListAsync();

        //        var company1 = new Company
        //        {
        //            Name = "Smit Elektrotechniek",
        //            LocationCode = "1131JV",
        //            LocationName = "Volendam",
        //            Latitude = 52.50251384M,
        //            Longitude = 5.07937321M,
        //            DistanceRange = 75,
        //            CompanyExpertise = seededExpertise.First().SubExperties
        //           .Select(x => new CompanyExperty
        //           {
        //               ExpertyId = x.ExpertyId,
        //               SubExpertyId = x.Id
        //           }).ToList(),
        //            CompanyCustomerSegments = new List<CompanyCustomerSegment>
        //            {
        //                new CompanyCustomerSegment
        //                {
        //                    CustomerSegmentId = seededCustomerSegments.First().Id
        //                }
        //            }
        //        };
        //        var company2 = new Company
        //        {
        //            Name = "Kemtec",
        //            LocationCode = "6021PW",
        //            LocationName = "Budel",
        //            Latitude = 51.26183977M,
        //            Longitude = 5.59786545M,
        //            DistanceRange = 75,
        //            CompanyExpertise = seededExpertise.Skip(1).First().SubExperties
        //            .Select(x => new CompanyExperty
        //            {
        //                ExpertyId = x.ExpertyId,
        //                SubExpertyId = x.Id
        //            }).ToList(),
        //            CompanyCustomerSegments = new List<CompanyCustomerSegment>
        //            {
        //                new CompanyCustomerSegment
        //                {
        //                    CustomerSegmentId = seededCustomerSegments.Skip(1).First().Id
        //                },
        //                new CompanyCustomerSegment
        //                {
        //                    CustomerSegmentId = seededCustomerSegments.Skip(2).First().Id
        //                }
        //            }
        //        };
        //        var company3 = new Company
        //        {
        //            Name = "Schuurman Elektrotechniek",
        //            LocationCode = "8271RD",
        //            LocationName = "IJsselmuiden",
        //            Latitude = 52.55536017M,
        //            Longitude = 5.9311433M,
        //            DistanceRange = 75,
        //            CompanyExpertise = seededExpertise.Skip(2).First().SubExperties
        //          .Select(x => new CompanyExperty
        //          {
        //              ExpertyId = x.ExpertyId,
        //              SubExpertyId = x.Id
        //          }).ToList(),
        //            CompanyCustomerSegments = new List<CompanyCustomerSegment>
        //            {
        //                new CompanyCustomerSegment
        //                {
        //                    CustomerSegmentId = seededCustomerSegments.Skip(3).First().Id
        //                }
        //            }
        //        };
        //        await _context.Companies.AddRangeAsync(company1, company2, company3);

        //        var user1 = new User
        //        {
        //            Name = "John Doe",
        //            EmailAddress = "user@hig.nl",
        //            PhoneNumber = "+31-24-3611111",
        //            UserName = "user@hig.nl",
        //            CompanyId = company1.Id,
        //            Password = "***REMOVED***"
        //        };

        //        var user2 = new User
        //        {
        //            Name = "John Doe",
        //            EmailAddress = "user@giant.nl",
        //            PhoneNumber = "+31-6-12345678",
        //            UserName = "user@giant.nl",
        //            CompanyId = company2.Id,
        //            Password = "***REMOVED***"
        //        };

        //        var user3 = new User
        //        {
        //            Name = "John Doe",
        //            EmailAddress = "user@velgsib.nl",
        //            PhoneNumber = "+31-6-12345679",
        //            UserName = "user@velgsib.nl",
        //            CompanyId = company3.Id,
        //            Password = "***REMOVED***"
        //        };
        //        await _context.Users.AddRangeAsync(user1, user2, user3);
        //    }

        //    await _context.SaveChangesAsync();
        //}
        //catch (Exception e)
        //{
        //    throw;
        //}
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