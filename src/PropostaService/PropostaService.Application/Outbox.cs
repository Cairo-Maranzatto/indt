namespace PropostaService.Application;

public interface IOutboxEnqueuer
{
    Task EnqueueAsync(string type, string payload, DateTimeOffset occurredOn, CancellationToken cancellationToken);
}
