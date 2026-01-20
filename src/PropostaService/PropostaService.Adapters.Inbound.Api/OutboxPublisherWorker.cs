namespace PropostaService.Adapters.Inbound.Api;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PropostaService.Adapters.Outbound.Messaging;
using PropostaService.Adapters.Outbound.Persistence;

public sealed class OutboxPublisherWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OutboxPublisherWorker> _logger;
    private readonly IConfiguration _configuration;
    private bool _loggedRabbitMqNotConfigured;

    public OutboxPublisherWorker(IServiceScopeFactory scopeFactory, ILogger<OutboxPublisherWorker> logger, IConfiguration configuration)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = TimeSpan.FromSeconds(5);

            var rabbitMqHost = _configuration["RabbitMQ:Host"];
            if (string.IsNullOrWhiteSpace(rabbitMqHost))
            {
                if (!_loggedRabbitMqNotConfigured)
                {
                    _logger.LogWarning("RabbitMQ:Host não configurado. Publicação de eventos via outbox está desabilitada até configurar RabbitMQ.");
                    _loggedRabbitMqNotConfigured = true;
                }

                delay = TimeSpan.FromSeconds(60);

                try
                {
                    await Task.Delay(delay, stoppingToken);
                }
                catch (TaskCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    return;
                }

                continue;
            }

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<PropostaDbContext>();
                var publisher = scope.ServiceProvider.GetRequiredService<IEventPublisher>();

                var pending = await db.OutboxMessages
                    .Where(x => x.ProcessedOn == null)
                    .OrderBy(x => x.OccurredOn)
                    .Take(20)
                    .ToListAsync(stoppingToken);

                if (pending.Count == 0)
                {
                    delay = TimeSpan.FromSeconds(15);
                }

                foreach (var msg in pending)
                {
                    try
                    {
                        await publisher.PublishAsync(msg.Type, msg.Payload, stoppingToken);
                        msg.ProcessedOn = DateTimeOffset.UtcNow;
                        msg.LastError = null;
                    }
                    catch (Exception ex)
                    {
                        msg.AttemptCount += 1;
                        msg.LastError = ex.Message;
                        _logger.LogWarning(ex, "Falha ao publicar outbox message {OutboxId}. Tentativas={AttemptCount}", msg.Id, msg.AttemptCount);
                    }
                }

                if (pending.Count > 0)
                {
                    await db.SaveChangesAsync(stoppingToken);
                }
            }
            catch (TaskCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro no worker de outbox");
            }

            try
            {
                await Task.Delay(delay, stoppingToken);
            }
            catch (TaskCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
        }
    }
}
