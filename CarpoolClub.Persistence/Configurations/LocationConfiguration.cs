namespace CarpoolClub.Persistence.Configurations;

// Entity configuration class for the Location entity, inheriting from AuditableEntityConfiguration
public class LocationConfiguration : AuditableEntityConfiguration<Location>
{
    // Override method to configure the Location entity
    public override void Configure(EntityTypeBuilder<Location> builder)
    {
        // Call the base configuration method from AuditableEntityConfiguration
        base.Configure(builder);

        // Set the table name for the Location entity
        builder.ToTable("Locations");

        // Configure properties of the Location entity
        builder.Property(x => x.Name).IsRequired();
    }
}
