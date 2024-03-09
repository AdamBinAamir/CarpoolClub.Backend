namespace CarpoolClub.Persistence.Configurations;

// Entity configuration class for the User entity
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    // Method to configure the User entity
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Set the table name for the User entity
        builder.ToTable("Users");

        // Configure properties of the User entity
        builder.Property(x => x.EmailAddress).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Password).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(50).IsRequired();
        builder.Property(x => x.UserName).HasMaxLength(50).IsRequired();
        builder.Property(x => x.PhoneNumber).IsRequired().HasMaxLength(20);
    }
}
