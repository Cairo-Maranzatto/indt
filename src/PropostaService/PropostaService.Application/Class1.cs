namespace PropostaService.Application;

using PropostaService.Domain;

public interface IClock
{
    DateTimeOffset Now { get; }
}

public interface IPropostaRepository
{
    Task AddAsync(Proposta proposta, CancellationToken cancellationToken);
    Task<Proposta?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Proposta>> ListAsync(int skip, int take, CancellationToken cancellationToken);
    Task UpdateAsync(Proposta proposta, CancellationToken cancellationToken);
}

public sealed record CriarPropostaRequest(
    string CpfCnpj,
    string NomeSegurado,
    string TipoSeguro,
    decimal ValorCobertura);

public sealed record PropostaResponse(
    Guid Id,
    PropostaStatus Status,
    string CpfCnpj,
    string NomeSegurado,
    string TipoSeguro,
    decimal ValorCobertura,
    DateTimeOffset CriadaEm,
    DateTimeOffset AtualizadaEm);

public sealed record AlterarStatusPropostaRequest(PropostaStatus Status);

public sealed class CriarPropostaUseCase
{
    private readonly IPropostaRepository _repository;
    private readonly IClock _clock;

    public CriarPropostaUseCase(IPropostaRepository repository, IClock clock)
    {
        _repository = repository;
        _clock = clock;
    }

    public async Task<PropostaResponse> ExecuteAsync(CriarPropostaRequest request, CancellationToken cancellationToken)
    {
        var proposta = Proposta.Criar(
            id: Guid.NewGuid(),
            cpfCnpj: request.CpfCnpj,
            nomeSegurado: request.NomeSegurado,
            tipoSeguro: request.TipoSeguro,
            valorCobertura: request.ValorCobertura,
            agora: _clock.Now);

        await _repository.AddAsync(proposta, cancellationToken);

        return Map(proposta);
    }

    private static PropostaResponse Map(Proposta p) => new(
        p.Id,
        p.Status,
        p.CpfCnpj,
        p.NomeSegurado,
        p.TipoSeguro,
        p.ValorCobertura,
        p.CriadaEm,
        p.AtualizadaEm);
}

public sealed class ListarPropostasUseCase
{
    private readonly IPropostaRepository _repository;

    public ListarPropostasUseCase(IPropostaRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<PropostaResponse>> ExecuteAsync(int skip, int take, CancellationToken cancellationToken)
    {
        var propostas = await _repository.ListAsync(skip, take, cancellationToken);
        return propostas.Select(p => new PropostaResponse(
            p.Id,
            p.Status,
            p.CpfCnpj,
            p.NomeSegurado,
            p.TipoSeguro,
            p.ValorCobertura,
            p.CriadaEm,
            p.AtualizadaEm)).ToList();
    }
}

public sealed class ObterPropostaPorIdUseCase
{
    private readonly IPropostaRepository _repository;

    public ObterPropostaPorIdUseCase(IPropostaRepository repository)
    {
        _repository = repository;
    }

    public async Task<PropostaResponse?> ExecuteAsync(Guid id, CancellationToken cancellationToken)
    {
        var proposta = await _repository.GetByIdAsync(id, cancellationToken);
        if (proposta is null)
        {
            return null;
        }

        return new PropostaResponse(
            proposta.Id,
            proposta.Status,
            proposta.CpfCnpj,
            proposta.NomeSegurado,
            proposta.TipoSeguro,
            proposta.ValorCobertura,
            proposta.CriadaEm,
            proposta.AtualizadaEm);
    }
}

public sealed class AlterarStatusPropostaUseCase
{
    private readonly IPropostaRepository _repository;
    private readonly IClock _clock;
    private readonly IOutboxEnqueuer _outbox;

    public AlterarStatusPropostaUseCase(IPropostaRepository repository, IClock clock, IOutboxEnqueuer outbox)
    {
        _repository = repository;
        _clock = clock;
        _outbox = outbox;
    }

    public async Task<PropostaResponse> ExecuteAsync(Guid id, AlterarStatusPropostaRequest request, CancellationToken cancellationToken)
    {
        var proposta = await _repository.GetByIdAsync(id, cancellationToken);

        if (proposta is null)
        {
            throw new InvalidOperationException("Proposta não encontrada");
        }

        var now = _clock.Now;
        proposta.AlterarStatus(request.Status, now);

        var payload = System.Text.Json.JsonSerializer.Serialize(new
        {
            propostaId = proposta.Id,
            status = proposta.Status,
            occurredOn = now,
        });

        await _outbox.EnqueueAsync(
            type: "PropostaStatusAlterado",
            payload: payload,
            occurredOn: now,
            cancellationToken: cancellationToken);

        await _repository.UpdateAsync(proposta, cancellationToken);

        return new PropostaResponse(
            proposta.Id,
            proposta.Status,
            proposta.CpfCnpj,
            proposta.NomeSegurado,
            proposta.TipoSeguro,
            proposta.ValorCobertura,
            proposta.CriadaEm,
            proposta.AtualizadaEm);
    }
}
