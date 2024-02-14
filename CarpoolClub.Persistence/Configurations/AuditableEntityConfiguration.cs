using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CarpoolClub.Persistence.Configurations;
public class AuditableEntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : AuditableEntity
{
    public virtual void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.Property(x => x.CreatedDate).HasConversion(v => v.ToUniversalTime(), v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
        builder.Property(x => x.LastModifiedDate).HasConversion(new NullableDateTimeConverter());
        builder.Property(x => x.DeletedDate).HasConversion(new NullableDateTimeConverter());
    }
}


public class NullableDateTimeConverter : ValueConverter<DateTime?, DateTime?>
{
    public NullableDateTimeConverter(ConverterMappingHints? mappingHints = null)
        : base(
              v => v.HasValue ? v.Value.ToUniversalTime() : null,
              v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : null,
              mappingHints
            )
    { }
}