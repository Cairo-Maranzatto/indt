namespace PropostaService.Adapters.Outbound.Persistence;

public sealed class OutboxMessage
{
    public Guid Id { get; set; }

    public DateTimeOffset OccurredOn { get; set; }

    public string Type { get; set; } = string.Empty;

    public string Payload { get; set; } = string.Empty;

    public DateTimeOffset? ProcessedOn { get; set; }

    public int AttemptCount { get; set; }

    public string? LastError { get; set; }
}
