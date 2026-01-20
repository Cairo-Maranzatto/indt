namespace ContratacaoService.Adapters.Outbound.Persistence;

using ContratacaoService.Application;
using ContratacaoService.Domain;
using Microsoft.EntityFrameworkCore;

public sealed class PropostaStatusCacheRepository : IPropostaStatusCache
{
    private readonly ContratacaoDbContext _db;

    public PropostaStatusCacheRepository(ContratacaoDbContext db)
    {
        _db = db;
    }

    public async Task<PropostaStatus?> GetStatusAsync(Guid propostaId, CancellationToken cancellationToken)
    {
        var entry = await _db.PropostaStatusCache.AsNoTracking()
            .FirstOrDefaultAsync(x => x.PropostaId == propostaId, cancellationToken);

        return entry?.Status;
    }

    public async Task UpsertAsync(Guid propostaId, PropostaStatus status, DateTimeOffset updatedAt, CancellationToken cancellationToken)
    {
        var entry = await _db.PropostaStatusCache
            .FirstOrDefaultAsync(x => x.PropostaId == propostaId, cancellationToken);

        if (entry is null)
        {
            _db.PropostaStatusCache.Add(new PropostaStatusCacheEntry
            {
                PropostaId = propostaId,
                Status = status,
                UpdatedAt = updatedAt,
            });
        }
        else
        {
            entry.Status = status;
            entry.UpdatedAt = updatedAt;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}
