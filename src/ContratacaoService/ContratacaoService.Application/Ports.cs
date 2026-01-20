namespace ContratacaoService.Application;

using ContratacaoService.Domain;

public interface IContratacaoRepository
{
    Task AddAsync(Contratacao contratacao, CancellationToken cancellationToken);
    Task<Contratacao?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Contratacao>> ListAsync(int skip, int take, CancellationToken cancellationToken);
    Task<bool> ExistsByPropostaIdAsync(Guid propostaId, CancellationToken cancellationToken);
}

public interface IPropostaStatusCache
{
    Task<PropostaStatus?> GetStatusAsync(Guid propostaId, CancellationToken cancellationToken);

    Task UpsertAsync(Guid propostaId, PropostaStatus status, DateTimeOffset updatedAt, CancellationToken cancellationToken);
}

public interface IPropostaStatusSource
{
    Task<PropostaStatus?> GetStatusAsync(Guid propostaId, CancellationToken cancellationToken);
}
