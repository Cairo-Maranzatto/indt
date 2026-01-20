namespace ContratacaoService.UnitTests;

using ContratacaoService.Application;
using ContratacaoService.Domain;

public sealed class QueriesUseCasesTests
{
    [Fact]
    public async Task ObterContratacaoPorId_QuandoNaoExiste_DeveRetornarNull()
    {
        var repo = new FakeContratacaoRepository();
        var useCase = new ObterContratacaoPorIdUseCase(repo);

        var result = await useCase.ExecuteAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task ObterContratacaoPorId_QuandoExiste_DeveRetornar()
    {
        var propostaId = Guid.NewGuid();
        var repo = new FakeContratacaoRepository();
        var contratacao = Contratacao.Criar(propostaId, DateTimeOffset.UtcNow);
        await repo.AddAsync(contratacao, CancellationToken.None);

        var useCase = new ObterContratacaoPorIdUseCase(repo);

        var result = await useCase.ExecuteAsync(contratacao.Id, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(contratacao.Id, result!.Id);
        Assert.Equal(propostaId, result.PropostaId);
    }

    [Fact]
    public async Task ListarContratacoes_DevePaginar()
    {
        var repo = new FakeContratacaoRepository();
        var baseTime = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        for (var i = 0; i < 5; i++)
        {
            await repo.AddAsync(Contratacao.Criar(Guid.NewGuid(), baseTime.AddMinutes(i)), CancellationToken.None);
        }

        var useCase = new ListarContratacoesUseCase(repo);

        var page = await useCase.ExecuteAsync(skip: 2, take: 2, CancellationToken.None);

        Assert.Equal(2, page.Count);
        Assert.Equal(repo.Items.OrderBy(x => x.ContratadaEm).Skip(2).First().Id, page[0].Id);
    }
}
