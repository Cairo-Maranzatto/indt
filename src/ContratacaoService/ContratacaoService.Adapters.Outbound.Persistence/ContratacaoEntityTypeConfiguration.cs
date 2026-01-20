namespace ContratacaoService.Adapters.Outbound.Persistence;

using ContratacaoService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class ContratacaoEntityTypeConfiguration : IEntityTypeConfiguration<Contratacao>
{
    public void Configure(EntityTypeBuilder<Contratacao> builder)
    {
        builder.ToTable("contratacoes", schema: "contratacoes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PropostaId)
            .IsRequired();

        builder.HasIndex(x => x.PropostaId)
            .IsUnique();

        builder.Property(x => x.ContratadaEm)
            .IsRequired();
    }
}
