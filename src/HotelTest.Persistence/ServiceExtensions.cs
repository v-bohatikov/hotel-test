using HotelTest.Application.Infrastructure;
using HotelTest.Persistence.Repositories;
using HotelTest.Persistence.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HotelTest.Persistence;

public static class ServiceExtensions
{
    public static IServiceCollection AddPersistenceServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("HotelDb");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'HotelDb' is not configured.");
        }

        services.AddDbContext<HotelDbContext>(options =>
            options.UseNpgsql(connectionString)
                .UseSeeding((context, _) => DataSeeder.Seed(context))
                .UseAsyncSeeding(async (context, _, cancellationToken) =>
                    await DataSeeder.SeedAsync(context, cancellationToken)));

        services.AddScoped<IHotelRepository, HotelRepository>();

        return services;
    }

    public static async Task MigrateDatabaseAsync(
        this IServiceProvider serviceProvider,
        CancellationToken cancellationToken = default)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<HotelDbContext>();
        await context.Database.MigrateAsync(cancellationToken);
    }
}