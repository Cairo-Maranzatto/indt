namespace ContratacaoService.Adapters.Outbound.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class PropostaStatusCacheEntityTypeConfiguration : IEntityTypeConfiguration<PropostaStatusCacheEntry>
{
    public void Configure(EntityTypeBuilder<PropostaStatusCacheEntry> builder)
    {
        builder.ToTable("propostas_status_cache", schema: "contratacoes");

        builder.HasKey(x => x.PropostaId);

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired();
    }
}
