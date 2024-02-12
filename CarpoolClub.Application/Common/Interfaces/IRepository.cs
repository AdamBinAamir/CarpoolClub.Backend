using System.Linq.Expressions;

namespace CarpoolClub.Application.Common.Interfaces;

public interface IRepository<TEntity> where TEntity : BaseEntity
{
    Task CreateAsync(List<TEntity> entity);
    Task CreateAsync(TEntity entity);
    void Delete(TEntity entity);
    Task<TEntity?> Find(Expression<Func<TEntity, bool>> expression);
    IQueryable<TEntity> GetAll();
    Task<IReadOnlyList<TEntity>> GetListAsync();
    Task SaveChangesAsync();
    void Update(TEntity entity);
}
