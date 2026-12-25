using AutoMapper;
using CarpoolClub.Application.Common.Interfaces;
using CarpoolClub.Application.Rides.Commands.CreateRide;
using CarpoolClub.Application.Rides;
using CarpoolClub.Domain.Entities;
using CarpoolClub.Persistence;
using CarpoolClub.Persistence.Interceptors;
using CarpoolClub.Persistence.Repositories;
using CarpoolClub.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace CarpoolClub.Tests;

public class FakeCurrentUser : ICurrentUserService
{
    public Guid Id { get; set; } = Guid.NewGuid();
}

public class RideTestHarness : IDisposable
{
    public FakeCurrentUser CurrentUser { get; } = new();
    public ApplicationDbContext Db { get; }
    public IUnitOfWork UnitOfWork { get; }
    public IMapper Mapper { get; }

    public RideTestHarness()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .AddInterceptors(new AuditableEntityInterceptor(CurrentUser), new SoftDeleteInterceptor())
            .Options;

        Db = new ApplicationDbContext(options);
        UnitOfWork = new UnitOfWork(Db);
        Mapper = new MapperConfiguration(cfg => cfg.AddMaps(typeof(RideDto).Assembly)).CreateMapper();
    }

    public async Task<Guid> CreateRideAsync(int seats, DateTime? departure = null)
    {
        var handler = new CreateRideCommandHandler(UnitOfWork, Mapper);
        var ride = await handler.Handle(new CreateRideCommand
        {
            Departure = "Islamabad",
            Arrival = "Rawalpindi",
            PersonCapacity = seats,
            Price = 500,
            DepartureTime = departure ?? DateTime.UtcNow.AddDays(1),
        }, default);
        return ride.Id;
    }

    public void Dispose()
    {
        Db.Dispose();
    }
}
