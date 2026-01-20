namespace ContratacaoService.Adapters.Outbound.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ContratacaoService.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddContratacaoPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ContratacaoDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            options.UseNpgsql(connectionString);
        });

        services.AddScoped<IContratacaoRepository, ContratacaoRepository>();
        services.AddScoped<IPropostaStatusCache, PropostaStatusCacheRepository>();
        services.AddScoped<PropostaStatusCacheRepository>();

        return services;
    }
}
