namespace CarpoolClub.Persistence.Configurations;
public class LocationConfiguration : AuditableEntityConfiguration<Location>
{
    public override void Configure(EntityTypeBuilder<Location> builder)
    {
        base.Configure(builder);
        builder.ToTable("Locations");
        builder.Property(x => x.Name).IsRequired();
    }
}
