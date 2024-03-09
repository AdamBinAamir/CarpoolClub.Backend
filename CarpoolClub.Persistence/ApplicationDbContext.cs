namespace CarpoolClub.Persistence;

// DbContext class for interacting with the database
public class ApplicationDbContext : DbContext
{
    // Constructor to initialize the DbContext with options
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // DbSet properties representing database tables
    public DbSet<User> Users { get; set; }
    public DbSet<Ride> Rides { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<Setting> Settings { get; set; }

    // Method for configuring the model relationships and applying configurations
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply configurations from the assembly (Entity Configuration classes)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Apply soft delete query filter
        modelBuilder.ApplySoftDeleteQueryFilter();
    }

    // Method for configuring DbContext options (if needed)
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        // Additional configuration can be added here if needed
    }
}
