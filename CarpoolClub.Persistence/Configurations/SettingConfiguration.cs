namespace CarpoolClub.Persistence.Configurations;

// Entity configuration class for the Setting entity
public class SettingConfiguration : IEntityTypeConfiguration<Setting>
{
    // Method to configure the Setting entity
    public void Configure(EntityTypeBuilder<Setting> builder)
    {
        // Set the table name for the Setting entity
        builder.ToTable("Settings");

        // Configure the relationship between Setting and User entities
        builder.HasOne(x => x.User)
            .WithOne(u => u.Setting)
            .IsRequired();

        // Configure properties of the Setting entity
        builder.Property(x => x.TextSize).IsRequired();
        builder.Property(x => x.TextColor).IsRequired();
        builder.Property(x => x.PrimaryColor).IsRequired();
        builder.Property(x => x.SecondaryColor).IsRequired();
    }
}
