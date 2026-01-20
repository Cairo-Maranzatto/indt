namespace PropostaService.Adapters.Outbound.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PropostaService.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPropostaPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<PropostaDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            options.UseNpgsql(connectionString);
        });

        services.AddScoped<IPropostaRepository, PropostaRepository>();
        services.AddScoped<IOutboxEnqueuer, OutboxEnqueuer>();

        return services;
    }
}
