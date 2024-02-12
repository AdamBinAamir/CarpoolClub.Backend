using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CarpoolClub.Persistence.Configurations;
public class FilterProfileConfiguration : IEntityTypeConfiguration<FilterProfile>
{
    public void Configure(EntityTypeBuilder<FilterProfile> builder)
    {
        builder.ToTable("FilterProfiles");
        builder.Property(x => x.Name).IsRequired();
        builder.HasOne(x => x.User)
            .WithMany(x => x.FilterProfiles)
            .HasForeignKey(x => x.UserId);

    }
}
