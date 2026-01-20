namespace PropostaService.Adapters.Outbound.Persistence;

using Microsoft.EntityFrameworkCore;
using PropostaService.Application;
using PropostaService.Domain;

public sealed class PropostaRepository : IPropostaRepository
{
    private readonly PropostaDbContext _db;

    public PropostaRepository(PropostaDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Proposta proposta, CancellationToken cancellationToken)
    {
        await _db.Propostas.AddAsync(proposta, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task<Proposta?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _db.Propostas.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Proposta>> ListAsync(int skip, int take, CancellationToken cancellationToken)
    {
        if (skip < 0) skip = 0;
        if (take <= 0) take = 10;
        if (take > 100) take = 100;

        return await _db.Propostas
            .AsNoTracking()
            .OrderByDescending(x => x.CriadaEm)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateAsync(Proposta proposta, CancellationToken cancellationToken)
    {
        _db.Propostas.Update(proposta);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
