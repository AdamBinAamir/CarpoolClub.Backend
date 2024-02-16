namespace CarpoolClub.Persistence.Configurations;
public class SettingConfiguration : IEntityTypeConfiguration<Setting>
{
    public void Configure(EntityTypeBuilder<Setting> builder)
    {
        builder.ToTable("Settings");
        builder.HasOne(x => x.User)
            .WithOne(u => u.Setting)
            .IsRequired();
        builder.Property(x => x.TextSize).IsRequired();
        builder.Property(x => x.TextColor).IsRequired();
        builder.Property(x => x.PrimaryColor).IsRequired();
        builder.Property(x => x.SecondaryColor).IsRequired();
    }
}
