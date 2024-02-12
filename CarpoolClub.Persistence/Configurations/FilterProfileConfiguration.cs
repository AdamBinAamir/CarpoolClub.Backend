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

        builder.OwnsOne(
           profile => profile.Filters, builder =>
           {
               builder.ToJson();
               builder.Property(p => p.Expertise).HasJsonConversion();
               builder.Property(p => p.SubExpertise).HasJsonConversion();
               builder.Property(p => p.CustomerSegments).HasJsonConversion();
               builder.Property(p => p.Customers).HasJsonConversion();
               builder.Property(p => p.Brands).HasJsonConversion();
               builder.Property(p => p.Cities).HasJsonConversion();
           });
    }
}

public static class ValueConversionExtensions
{
    public static PropertyBuilder<T> HasJsonConversion<T>(this PropertyBuilder<T> propertyBuilder)
    {
        ValueConverter<T, string> converter = new ValueConverter<T, string>(
            v => JsonConvert.SerializeObject(v),
            v => JsonConvert.DeserializeObject<T>(v));

        ValueComparer<T> comparer = new ValueComparer<T>(
            (l, r) => JsonConvert.SerializeObject(l) == JsonConvert.SerializeObject(r),
            v => v == null ? 0 : JsonConvert.SerializeObject(v).GetHashCode(),
            v => JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(v)));

        propertyBuilder.HasConversion(converter);
        propertyBuilder.Metadata.SetValueConverter(converter);
        propertyBuilder.Metadata.SetValueComparer(comparer);

        return propertyBuilder;
    }
}