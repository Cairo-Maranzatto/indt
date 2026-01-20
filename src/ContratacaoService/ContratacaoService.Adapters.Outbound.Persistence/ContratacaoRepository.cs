namespace ContratacaoService.Adapters.Outbound.Persistence;

using ContratacaoService.Application;
using ContratacaoService.Domain;
using Microsoft.EntityFrameworkCore;

public sealed class ContratacaoRepository : IContratacaoRepository
{
    private readonly ContratacaoDbContext _db;

    public ContratacaoRepository(ContratacaoDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Contratacao contratacao, CancellationToken cancellationToken)
    {
        _db.Contratacoes.Add(contratacao);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task<Contratacao?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _db.Contratacoes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Contratacao>> ListAsync(int skip, int take, CancellationToken cancellationToken)
    {
        return await _db.Contratacoes.AsNoTracking()
            .OrderByDescending(x => x.ContratadaEm)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsByPropostaIdAsync(Guid propostaId, CancellationToken cancellationToken)
    {
        return _db.Contratacoes.AsNoTracking().AnyAsync(x => x.PropostaId == propostaId, cancellationToken);
    }
}
