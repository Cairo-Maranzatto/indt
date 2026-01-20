namespace PropostaService.Domain;

public enum PropostaStatus
{
    EmAnalise = 1,
    Aprovada = 2,
    Rejeitada = 3,
}

public sealed class Proposta
{
    public Guid Id { get; private set; }
    public PropostaStatus Status { get; private set; }

    public string CpfCnpj { get; private set; } = string.Empty;
    public string NomeSegurado { get; private set; } = string.Empty;
    public string TipoSeguro { get; private set; } = string.Empty;
    public decimal ValorCobertura { get; private set; }

    public DateTimeOffset CriadaEm { get; private set; }
    public DateTimeOffset AtualizadaEm { get; private set; }

    private Proposta()
    {
    }

    public static Proposta Criar(
        Guid id,
        string cpfCnpj,
        string nomeSegurado,
        string tipoSeguro,
        decimal valorCobertura,
        DateTimeOffset agora)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Id inválido", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(cpfCnpj))
        {
            throw new ArgumentException("CpfCnpj é obrigatório", nameof(cpfCnpj));
        }

        if (string.IsNullOrWhiteSpace(nomeSegurado))
        {
            throw new ArgumentException("NomeSegurado é obrigatório", nameof(nomeSegurado));
        }

        if (string.IsNullOrWhiteSpace(tipoSeguro))
        {
            throw new ArgumentException("TipoSeguro é obrigatório", nameof(tipoSeguro));
        }

        if (valorCobertura <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(valorCobertura), "ValorCobertura deve ser maior que zero");
        }

        return new Proposta
        {
            Id = id,
            Status = PropostaStatus.EmAnalise,
            CpfCnpj = cpfCnpj.Trim(),
            NomeSegurado = nomeSegurado.Trim(),
            TipoSeguro = tipoSeguro.Trim(),
            ValorCobertura = valorCobertura,
            CriadaEm = agora,
            AtualizadaEm = agora,
        };
    }

    public void AlterarStatus(PropostaStatus novoStatus, DateTimeOffset agora)
    {
        if (Status == novoStatus)
        {
            return;
        }

        if (Status != PropostaStatus.EmAnalise)
        {
            throw new InvalidOperationException("Não é permitido alterar status de uma proposta que já foi finalizada");
        }

        if (novoStatus is not (PropostaStatus.Aprovada or PropostaStatus.Rejeitada))
        {
            throw new InvalidOperationException("Transição de status inválida");
        }

        Status = novoStatus;
        AtualizadaEm = agora;
    }
}
