namespace ContratacaoService.Adapters.Inbound.Api;

using System.Text;
using System.Text.Json;
using ContratacaoService.Application;
using ContratacaoService.Domain;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

public sealed class PropostaStatusConsumerWorker : BackgroundService
{
    private readonly IConfiguration _configuration;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PropostaStatusConsumerWorker> _logger;

    public PropostaStatusConsumerWorker(IConfiguration configuration, IServiceScopeFactory scopeFactory, ILogger<PropostaStatusConsumerWorker> logger)
    {
        _configuration = configuration;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var host = _configuration["RabbitMQ:Host"];
        var username = _configuration["RabbitMQ:Username"];
        var password = _configuration["RabbitMQ:Password"];

        if (string.IsNullOrWhiteSpace(host))
        {
            _logger.LogWarning("RabbitMQ:Host não configurado. Consumer de status de propostas não será iniciado.");
            return;
        }

        var factory = new ConnectionFactory
        {
            HostName = host,
            UserName = string.IsNullOrWhiteSpace(username) ? "guest" : username,
            Password = string.IsNullOrWhiteSpace(password) ? "guest" : password,
            DispatchConsumersAsync = true,
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.ExchangeDeclare(exchange: "propostas.events", type: ExchangeType.Topic, durable: true, autoDelete: false);
        channel.QueueDeclare(queue: "contratacoes.propostas-status", durable: true, exclusive: false, autoDelete: false);
        channel.QueueBind(queue: "contratacoes.propostas-status", exchange: "propostas.events", routingKey: "PropostaStatusAlterado");

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.Received += async (_, ea) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                var evt = JsonSerializer.Deserialize<PropostaStatusAlteradoEvent>(json);

                if (evt is null)
                {
                    channel.BasicAck(ea.DeliveryTag, multiple: false);
                    return;
                }

                using var scope = _scopeFactory.CreateScope();
                var cache = scope.ServiceProvider.GetRequiredService<IPropostaStatusCache>();

                var status = (PropostaStatus)evt.Status;
                var occurredOn = evt.OccurredOn;

                await cache.UpsertAsync(evt.PropostaId, status, occurredOn, stoppingToken);

                channel.BasicAck(ea.DeliveryTag, multiple: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar mensagem do RabbitMQ");
                channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: true);
            }
        };

        channel.BasicConsume(queue: "contratacoes.propostas-status", autoAck: false, consumer: consumer);

        try
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
        }
        catch (TaskCanceledException)
        {
        }
    }

    private sealed class PropostaStatusAlteradoEvent
    {
        public Guid PropostaId { get; set; }
        public int Status { get; set; }
        public DateTimeOffset OccurredOn { get; set; }
    }
}
