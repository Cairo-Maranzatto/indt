namespace PropostaService.Adapters.Outbound.Persistence;

using PropostaService.Application;

public sealed class OutboxEnqueuer : IOutboxEnqueuer
{
    private readonly PropostaDbContext _db;

    public OutboxEnqueuer(PropostaDbContext db)
    {
        _db = db;
    }

    public Task EnqueueAsync(string type, string payload, DateTimeOffset occurredOn, CancellationToken cancellationToken)
    {
        _db.Set<OutboxMessage>().Add(new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = type,
            Payload = payload,
            OccurredOn = occurredOn,
            AttemptCount = 0,
            ProcessedOn = null,
            LastError = null,
        });

        return Task.CompletedTask;
    }
}
