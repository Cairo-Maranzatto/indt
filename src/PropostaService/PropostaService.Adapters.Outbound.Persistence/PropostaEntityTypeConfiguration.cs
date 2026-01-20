namespace PropostaService.Adapters.Outbound.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PropostaService.Domain;

public sealed class PropostaEntityTypeConfiguration : IEntityTypeConfiguration<Proposta>
{
    public void Configure(EntityTypeBuilder<Proposta> builder)
    {
        builder.ToTable("propostas", schema: "propostas");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.CpfCnpj)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(x => x.NomeSegurado)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.TipoSeguro)
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(x => x.ValorCobertura)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.CriadaEm)
            .IsRequired();

        builder.Property(x => x.AtualizadaEm)
            .IsRequired();
    }
}
