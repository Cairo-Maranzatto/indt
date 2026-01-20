namespace ContratacaoService.UnitTests;

using ContratacaoService.Application;
using ContratacaoService.Domain;

public sealed class CriarContratacaoUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_QuandoPropostaIdVazio_DeveLancar()
    {
        var repo = new FakeContratacaoRepository();
        var cache = new FakeStatusCache();
        var source = new FakeStatusSource();
        var clock = new FakeClock();
        var useCase = new CriarContratacaoUseCase(repo, cache, source, clock);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            useCase.ExecuteAsync(new CriarContratacaoRequest(Guid.Empty), CancellationToken.None));

        Assert.Equal("PropostaId inválido", ex.Message);
    }

    [Fact]
    public async Task ExecuteAsync_QuandoJaExisteContratacaoParaProposta_DeveLancar()
    {
        var propostaId = Guid.NewGuid();
        var repo = new FakeContratacaoRepository();
        await repo.AddAsync(Contratacao.Criar(propostaId, DateTimeOffset.UtcNow), CancellationToken.None);

        var cache = new FakeStatusCache();
        await cache.UpsertAsync(propostaId, PropostaStatus.Aprovada, DateTimeOffset.UtcNow, CancellationToken.None);

        var source = new FakeStatusSource();
        var clock = new FakeClock();
        var useCase = new CriarContratacaoUseCase(repo, cache, source, clock);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            useCase.ExecuteAsync(new CriarContratacaoRequest(propostaId), CancellationToken.None));

        Assert.Equal("Já existe contratação para esta proposta", ex.Message);
    }

    [Fact]
    public async Task ExecuteAsync_QuandoCacheVazioEOrigemRetornaStatus_DeveFazerUpsertEContinuar()
    {
        var propostaId = Guid.NewGuid();
        var repo = new FakeContratacaoRepository();
        var cache = new FakeStatusCache();
        var source = new FakeStatusSource { StatusToReturn = PropostaStatus.Aprovada };
        var clock = new FakeClock { Now = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) };
        var useCase = new CriarContratacaoUseCase(repo, cache, source, clock);

        var result = await useCase.ExecuteAsync(new CriarContratacaoRequest(propostaId), CancellationToken.None);

        Assert.Equal(propostaId, result.PropostaId);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(clock.Now, result.ContratadaEm);
        Assert.Equal(1, source.CallCount);
        Assert.True(cache.Items.ContainsKey(propostaId));
        Assert.Equal(PropostaStatus.Aprovada, cache.Items[propostaId].Status);
    }

    [Fact]
    public async Task ExecuteAsync_QuandoCacheVazioEOrigemNaoRetornaStatus_DeveLancar()
    {
        var propostaId = Guid.NewGuid();
        var repo = new FakeContratacaoRepository();
        var cache = new FakeStatusCache();
        var source = new FakeStatusSource { StatusToReturn = null };
        var clock = new FakeClock();
        var useCase = new CriarContratacaoUseCase(repo, cache, source, clock);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            useCase.ExecuteAsync(new CriarContratacaoRequest(propostaId), CancellationToken.None));

        Assert.Equal("Status da proposta não encontrado no cache", ex.Message);
        Assert.Equal(1, source.CallCount);
    }

    [Fact]
    public async Task ExecuteAsync_QuandoStatusNaoAprovado_DeveLancar()
    {
        var propostaId = Guid.NewGuid();
        var repo = new FakeContratacaoRepository();
        var cache = new FakeStatusCache();
        var source = new FakeStatusSource { StatusToReturn = PropostaStatus.Rejeitada };
        var clock = new FakeClock();
        var useCase = new CriarContratacaoUseCase(repo, cache, source, clock);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            useCase.ExecuteAsync(new CriarContratacaoRequest(propostaId), CancellationToken.None));

        Assert.Equal("Proposta não está aprovada", ex.Message);
    }
}
