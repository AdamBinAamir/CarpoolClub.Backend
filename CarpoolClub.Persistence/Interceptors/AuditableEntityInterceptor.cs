namespace CarpoolClub.Persistence.Interceptors;
public class AuditableEntityInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUserService _currentUserService;
    public AuditableEntityInterceptor(ICurrentUserService currentUserService)
    {

        _currentUserService = currentUserService;

    }
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplyEntityAudit(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        ApplyEntityAudit(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    private void ApplyEntityAudit(DbContext? context)
    {
        if (context == null) return;

        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry is not { Entity: AuditableEntity entity }) continue;

            if (entry.State == EntityState.Added)
            {
                entity.CreatedBy = _currentUserService.Id;
                entity.CreatedDate = DateTime.UtcNow;
            }

            if (entry.State == EntityState.Modified)
            {
                entity.LastModifiedBy = _currentUserService.Id;
                entity.LastModifiedDate = DateTime.UtcNow;
            }

            if (entry.State == EntityState.Deleted)
            {
                entity.DeletedBy = _currentUserService.Id;
                entity.DeletedDate = DateTime.UtcNow;
            }

        }
    }
}
