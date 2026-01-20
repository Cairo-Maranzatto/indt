namespace ContratacaoService.Adapters.Outbound.Persistence;

using ContratacaoService.Domain;
using Microsoft.EntityFrameworkCore;

public sealed class ContratacaoDbContext : DbContext
{
    public ContratacaoDbContext(DbContextOptions<ContratacaoDbContext> options)
        : base(options)
    {
    }

    public DbSet<Contratacao> Contratacoes => Set<Contratacao>();
    public DbSet<PropostaStatusCacheEntry> PropostaStatusCache => Set<PropostaStatusCacheEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ContratacaoEntityTypeConfiguration());
        modelBuilder.ApplyConfiguration(new PropostaStatusCacheEntityTypeConfiguration());
    }
}
