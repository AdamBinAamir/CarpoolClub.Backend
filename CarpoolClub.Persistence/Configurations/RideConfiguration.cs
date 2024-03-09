namespace CarpoolClub.Persistence.Configurations;

// Entity configuration class for the Ride entity
public class RidesConfiguration : IEntityTypeConfiguration<Ride>
{
    // Method to configure the Ride entity
    public void Configure(EntityTypeBuilder<Ride> builder)
    {
        // Set the table name for the Ride entity
        builder.ToTable("Rides");

        // Configure properties of the Ride entity
        builder.Property(x => x.Departure).IsRequired();
        builder.Property(x => x.Arrival).IsRequired();
        builder.Property(x => x.DepartureTime).IsRequired();
        builder.Property(x => x.Price).IsRequired();
        builder.Property(x => x.PersonCapacity).IsRequired();
    }
}
