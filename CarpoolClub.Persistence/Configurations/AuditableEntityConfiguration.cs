namespace CarpoolClub.Persistence.Configurations;

// Generic entity configuration class for auditable entities
public class AuditableEntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : AuditableEntity
{
    // Method to configure the auditable properties of the entity
    public virtual void Configure(EntityTypeBuilder<TEntity> builder)
    {
        // Configure CreatedDate property with UTC conversion
        builder.Property(x => x.CreatedDate).HasConversion(v => v.ToUniversalTime(), v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        // Configure LastModifiedDate and DeletedDate properties with custom nullable date time converter
        builder.Property(x => x.LastModifiedDate).HasConversion(new NullableDateTimeConverter());
        builder.Property(x => x.DeletedDate).HasConversion(new NullableDateTimeConverter());
    }
}

// Value converter class for handling nullable DateTime properties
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
