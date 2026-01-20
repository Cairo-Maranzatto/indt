namespace PropostaService.Adapters.Outbound.Persistence;

using Microsoft.EntityFrameworkCore;
using PropostaService.Domain;

public sealed class PropostaDbContext : DbContext
{
    public PropostaDbContext(DbContextOptions<PropostaDbContext> options)
        : base(options)
    {
    }

    public DbSet<Proposta> Propostas => Set<Proposta>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new PropostaEntityTypeConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageEntityTypeConfiguration());
    }
}
