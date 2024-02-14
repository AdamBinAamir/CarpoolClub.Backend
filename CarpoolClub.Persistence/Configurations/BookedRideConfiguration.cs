namespace CarpoolClub.Persistence.Configurations;
public class BookedRideConfiguration : AuditableEntityConfiguration<BookedRide>
{
    public void Configure(EntityTypeBuilder<BookedRide> builder)
    {
        base.Configure(builder);
        builder.ToTable("BookedRides");
        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Ride)
            .WithMany()
            .HasForeignKey(x => x.RideId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
