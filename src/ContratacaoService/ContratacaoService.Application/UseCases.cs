namespace ContratacaoService.Application;

using ContratacaoService.Domain;

public sealed record CriarContratacaoRequest(Guid PropostaId);

public sealed record ContratacaoResponse(Guid Id, Guid PropostaId, DateTimeOffset ContratadaEm);

public sealed class CriarContratacaoUseCase
{
    private readonly IContratacaoRepository _repository;
    private readonly IPropostaStatusCache _statusCache;
    private readonly IPropostaStatusSource _statusSource;
    private readonly IClock _clock;

    public CriarContratacaoUseCase(IContratacaoRepository repository, IPropostaStatusCache statusCache, IPropostaStatusSource statusSource, IClock clock)
    {
        _repository = repository;
        _statusCache = statusCache;
        _statusSource = statusSource;
        _clock = clock;
    }

    public async Task<ContratacaoResponse> ExecuteAsync(CriarContratacaoRequest request, CancellationToken cancellationToken)
    {
        if (request.PropostaId == Guid.Empty)
        {
            throw new InvalidOperationException("PropostaId inválido");
        }

        if (await _repository.ExistsByPropostaIdAsync(request.PropostaId, cancellationToken))
        {
            throw new InvalidOperationException("Já existe contratação para esta proposta");
        }

        var status = await _statusCache.GetStatusAsync(request.PropostaId, cancellationToken);

        if (status is null)
        {
            var fetched = await _statusSource.GetStatusAsync(request.PropostaId, cancellationToken);
            if (fetched is not null)
            {
                await _statusCache.UpsertAsync(request.PropostaId, fetched.Value, _clock.Now, cancellationToken);
                status = fetched;
            }
        }

        if (status is null)
        {
            throw new InvalidOperationException("Status da proposta não encontrado no cache");
        }

        if (status != PropostaStatus.Aprovada)
        {
            throw new InvalidOperationException("Proposta não está aprovada");
        }

        var contratacao = Contratacao.Criar(request.PropostaId, _clock.Now);
        await _repository.AddAsync(contratacao, cancellationToken);

        return new ContratacaoResponse(contratacao.Id, contratacao.PropostaId, contratacao.ContratadaEm);
    }
}

public sealed class ObterContratacaoPorIdUseCase
{
    private readonly IContratacaoRepository _repository;

    public ObterContratacaoPorIdUseCase(IContratacaoRepository repository)
    {
        _repository = repository;
    }

    public async Task<ContratacaoResponse?> ExecuteAsync(Guid id, CancellationToken cancellationToken)
    {
        var contratacao = await _repository.GetByIdAsync(id, cancellationToken);
        return contratacao is null ? null : new ContratacaoResponse(contratacao.Id, contratacao.PropostaId, contratacao.ContratadaEm);
    }
}

public sealed class ListarContratacoesUseCase
{
    private readonly IContratacaoRepository _repository;

    public ListarContratacoesUseCase(IContratacaoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ContratacaoResponse>> ExecuteAsync(int skip, int take, CancellationToken cancellationToken)
    {
        var list = await _repository.ListAsync(skip, take, cancellationToken);
        return list.Select(x => new ContratacaoResponse(x.Id, x.PropostaId, x.ContratadaEm)).ToList();
    }
}
