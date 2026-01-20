namespace ContratacaoService.UnitTests;

using ContratacaoService.Application;
using ContratacaoService.Domain;

internal sealed class FakeClock : IClock
{
    public DateTimeOffset Now { get; set; } = DateTimeOffset.UtcNow;
}

internal sealed class FakeContratacaoRepository : IContratacaoRepository
{
    private readonly List<Contratacao> _items = new();

    public Task AddAsync(Contratacao contratacao, CancellationToken cancellationToken)
    {
        _items.Add(contratacao);
        return Task.CompletedTask;
    }

    public Task<Contratacao?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<Contratacao>> ListAsync(int skip, int take, CancellationToken cancellationToken)
    {
        var list = _items.OrderBy(x => x.ContratadaEm).Skip(skip).Take(take).ToList();
        return Task.FromResult((IReadOnlyList<Contratacao>)list);
    }

    public Task<bool> ExistsByPropostaIdAsync(Guid propostaId, CancellationToken cancellationToken)
    {
        return Task.FromResult(_items.Any(x => x.PropostaId == propostaId));
    }

    public IReadOnlyList<Contratacao> Items => _items;
}

internal sealed class FakeStatusCache : IPropostaStatusCache
{
    private readonly Dictionary<Guid, (PropostaStatus Status, DateTimeOffset UpdatedAt)> _items = new();

    public Task<PropostaStatus?> GetStatusAsync(Guid propostaId, CancellationToken cancellationToken)
    {
        return Task.FromResult(_items.TryGetValue(propostaId, out var value) ? (PropostaStatus?)value.Status : null);
    }

    public Task UpsertAsync(Guid propostaId, PropostaStatus status, DateTimeOffset updatedAt, CancellationToken cancellationToken)
    {
        _items[propostaId] = (status, updatedAt);
        return Task.CompletedTask;
    }

    public IReadOnlyDictionary<Guid, (PropostaStatus Status, DateTimeOffset UpdatedAt)> Items => _items;
}

internal sealed class FakeStatusSource : IPropostaStatusSource
{
    public PropostaStatus? StatusToReturn { get; set; }

    public int CallCount { get; private set; }

    public Task<PropostaStatus?> GetStatusAsync(Guid propostaId, CancellationToken cancellationToken)
    {
        CallCount++;
        return Task.FromResult(StatusToReturn);
    }
}
