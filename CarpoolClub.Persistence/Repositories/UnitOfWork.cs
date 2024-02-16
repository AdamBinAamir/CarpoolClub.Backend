namespace CarpoolClub.Persistence.Repositories;
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;
    private IRepository<User>? usersRepository { get; set; }
    private IRepository<Ride>? ridesRepository { get; set; }
    private IRepository<Location>? locationsRepository { get; set; }
    private IRepository<BookedRide>? bookedRidesRepository { get; set; }
    private IRepository<Setting>? settingsRepository { get; set; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IRepository<User> Users
    {
        get
        {
            if (usersRepository is null)
                usersRepository = new EfCoreRepository<User>(_context);

            return usersRepository;
        }
    }

    public IRepository<Ride> Rides
    {
        get
        {
            if (ridesRepository is null)
                ridesRepository = new EfCoreRepository<Ride>(_context);

            return ridesRepository;
        }
    }
    public IRepository<Location> Locations
    {
        get
        {
            if (locationsRepository is null)
                locationsRepository = new EfCoreRepository<Location>(_context);

            return locationsRepository;
        }
    }

    public IRepository<BookedRide> BookedRides
    {
        get
        {
            if (bookedRidesRepository is null)
                bookedRidesRepository = new EfCoreRepository<BookedRide>(_context);

            return bookedRidesRepository;
        }
    }

    public IRepository<Setting> Settings
    {
        get
        {
            if (settingsRepository is null)
                settingsRepository = new EfCoreRepository<Setting>(_context);

            return settingsRepository;
        }
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is not null)
            await _transaction.CommitAsync(cancellationToken);
    }

    public async Task<int> CompleteAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
