using FacturationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FacturationService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var connectionString = config.GetConnectionString("DefaultConnection")
                               ?? "Host=localhost;Port=5432;Database=GUOT_FACTURATION;Username=facturation_user;Password=facturation_pass;";

        services.AddDbContext<AppDbContext>(opt => opt.UseNpgsql(connectionString, npgsqlOptions =>
            npgsqlOptions.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(30), errorCodesToAdd: null)));

        // HTTP clients de base ou services externes pourront être ajoutés ici
        services.AddHttpClient();

        // Plus tard : enregistrement des repositories, bus de messages (MassTransit), etc.

        return services;
    }
}



