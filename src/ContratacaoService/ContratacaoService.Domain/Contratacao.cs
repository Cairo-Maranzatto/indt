namespace ContratacaoService.Domain;

public sealed class Contratacao
{
    public Guid Id { get; private set; }

    public Guid PropostaId { get; private set; }

    public DateTimeOffset ContratadaEm { get; private set; }

    private Contratacao()
    {
    }

    private Contratacao(Guid id, Guid propostaId, DateTimeOffset contratadaEm)
    {
        Id = id;
        PropostaId = propostaId;
        ContratadaEm = contratadaEm;
    }

    public static Contratacao Criar(Guid propostaId, DateTimeOffset now)
    {
        return new Contratacao(Guid.NewGuid(), propostaId, now);
    }
}
