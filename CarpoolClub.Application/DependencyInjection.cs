namespace CarpoolClub.Application;

// Static class for Dependency Injection configuration
public static class DependencyInjection
{
    // Extension method to add application-related services to IServiceCollection
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Add MediatR for handling commands, queries, and events
        services.AddMediatR(configuration =>
        {
            // Register services from the current assembly
            configuration.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

            // Add validation behavior to the MediatR pipeline
            configuration.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));

            // Add logging behavior to the MediatR pipeline
            configuration.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehaviour<,>));
        });

        // Add AutoMapper for object-to-object mapping
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        // Add validators for FluentValidation
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Add in-memory distributed cache
        services.AddDistributedMemoryCache();

        // Add localization support
        services.AddLocalization();

        // Add Quartz for job scheduling
        services.AddQuartz(q =>
        {
            // Use in-memory store for Quartz
            q.UseInMemoryStore();
        });

        // Add Quartz hosted service and configure it to wait for jobs to complete
        services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

        // Return the updated IServiceCollection
        return services;
    }
}
