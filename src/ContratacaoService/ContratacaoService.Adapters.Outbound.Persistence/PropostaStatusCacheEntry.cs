namespace ContratacaoService.Adapters.Outbound.Persistence;

using ContratacaoService.Domain;

public sealed class PropostaStatusCacheEntry
{
    public Guid PropostaId { get; set; }

    public PropostaStatus Status { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }
}
