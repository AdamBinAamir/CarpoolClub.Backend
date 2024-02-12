namespace CarpoolClub.Persistence.Configurations;
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.Property(x => x.EmailAddress).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Password).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(50).IsRequired();
        builder.Property(x => x.UserName).HasMaxLength(50).IsRequired();
        builder.Property(x => x.PhoneNumber)
          .IsRequired().HasMaxLength(20);
    }
}
