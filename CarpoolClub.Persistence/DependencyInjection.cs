namespace CarpoolClub.Persistence;
public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>((builder, options) =>
        {
            options.UseSqlServer(configuration.GetConnectionString("CarpoolClubSqlConnection"),
               builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));
            options.AddInterceptors(builder.GetServices<ISaveChangesInterceptor>());

        });
        services.AddScoped<IUnitOfWork, UnitOfWork>();  
        services.AddScoped(typeof(IRepository<>), typeof(EfCoreRepository<>));

        services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();
        services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
        services.AddScoped<ISaveChangesInterceptor, SoftDeleteInterceptor>();
        services.AddScoped<ApplicationDbContextInitializer>();

        return services;
    }
}
