using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ATM.Infrastructure.Persistence;

public static class AtmPersistenceServiceCollectionExtensions
{
    public static IServiceCollection AddAtmPersistence(this IServiceCollection services, string connectionString)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<AtmDbContext>(options => options.UseSqlServer(connectionString));
        return services;
    }
}
