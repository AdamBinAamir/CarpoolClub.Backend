namespace CarpoolClub.Application.Common.Interfaces;
public interface IUnitOfWork : IDisposable
{
    public IRepository<User> Users { get; }
    public IRepository<Ride> Rides { get; }
    public IRepository<Location> Locations { get; }


    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task<int> CompleteAsync(CancellationToken cancellationToken = default);

}
