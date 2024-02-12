namespace CarpoolClub.Persistence.Repositories;
public class EfCoreRepository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
{
    private readonly ApplicationDbContext _context;
    public EfCoreRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task CreateAsync(TEntity entity)
    {
        await _context.Set<TEntity>().AddAsync(entity);
    }
    public async Task CreateAsync(List<TEntity> entity)
    {
        await _context.Set<TEntity>().AddRangeAsync(entity);
    }
    public void Delete(TEntity entity)
    {
        _context.Set<TEntity>().Remove(entity);
    }
    public async Task<TEntity?> Find(Expression<Func<TEntity, bool>> expression)
    {
        return await _context.Set<TEntity>().FirstOrDefaultAsync(expression);
    }
    public IQueryable<TEntity> GetAll()
    {
        return _context.Set<TEntity>().AsQueryable();
    }
    public async Task<IReadOnlyList<TEntity>> GetListAsync()
    {
        return await _context.Set<TEntity>().ToListAsync();
    }
    public void Update(TEntity entity)
    {
        _context.Set<TEntity>().Update(entity);
    }
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

}
