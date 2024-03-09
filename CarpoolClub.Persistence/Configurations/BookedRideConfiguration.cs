namespace CarpoolClub.Persistence.Configurations;

// Entity configuration class for the BookedRide entity, inheriting from AuditableEntityConfiguration
public class BookedRideConfiguration : AuditableEntityConfiguration<BookedRide>
{
    // Method to configure the BookedRide entity
    public void Configure(EntityTypeBuilder<BookedRide> builder)
    {
        // Call the base configuration method from AuditableEntityConfiguration
        base.Configure(builder);

        // Set the table name for the BookedRide entity
        builder.ToTable("BookedRides");

        // Configure the relationship with the User entity
        builder.HasOne(x => x.User)
            .WithMany() // Assuming there's a navigation property on User pointing to BookedRides
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade); // Cascade delete on User deletion

        // Configure the relationship with the Ride entity
        builder.HasOne(x => x.Ride)
            .WithMany() // Assuming there's a navigation property on Ride pointing to BookedRides
            .HasForeignKey(x => x.RideId)
            .OnDelete(DeleteBehavior.Cascade); // Cascade delete on Ride deletion
    }
}
