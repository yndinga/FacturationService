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
                               ?? "Server=localhost,1420;Database=GUOT_FACTURATION;User ID=sa;Password=DevStrongPwd@123;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True;";

        services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(connectionString, sqlOptions =>
            sqlOptions.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(30), errorNumbersToAdd: null)));

        // HTTP clients de base ou services externes pourront être ajoutés ici
        services.AddHttpClient();

        // Plus tard : enregistrement des repositories, bus de messages (MassTransit), etc.

        return services;
    }
}



