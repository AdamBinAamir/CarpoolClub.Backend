namespace CarpoolClub.Persistence.Configurations;
public class RidesConfiguration : IEntityTypeConfiguration<Ride>
{
    public void Configure(EntityTypeBuilder<Ride> builder)
    {
        builder.ToTable("Rides");
        builder.Property(x => x.Departure).IsRequired();
        builder.Property(x => x.Arrival).IsRequired();
        builder.Property(x => x.DepartureTime).IsRequired();
        builder.Property(x => x.Price).IsRequired();
        builder.Property(x => x.PersonCapacity).IsRequired();
    }
}
