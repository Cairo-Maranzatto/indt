namespace PropostaService.Adapters.Inbound.Api;

using PropostaService.Application;

public sealed class SystemClock : IClock
{
    public DateTimeOffset Now => DateTimeOffset.UtcNow;
}
