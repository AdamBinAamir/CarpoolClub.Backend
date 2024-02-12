namespace CarpoolClub.Persistence.Repositories;
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;
    private IRepository<User>? usersRepository { get; set; }
    private IRepository<FilterProfile>? filterProfilesRepository { get; set; }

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
    
    public IRepository<FilterProfile> FilterProfiles
    {
        get
        {
            if (filterProfilesRepository is null)
                filterProfilesRepository = new EfCoreRepository<FilterProfile>(_context);

            return filterProfilesRepository;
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
