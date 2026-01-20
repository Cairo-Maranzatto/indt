namespace PropostaService.Adapters.Outbound.Messaging;

using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using System.Text;

public interface IEventPublisher
{
    Task PublishAsync(string type, string payload, CancellationToken cancellationToken);
}

public sealed class RabbitMqPublisher : IEventPublisher
{
    private readonly IConfiguration _configuration;

    public RabbitMqPublisher(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public Task PublishAsync(string type, string payload, CancellationToken cancellationToken)
    {
        var host = _configuration["RabbitMQ:Host"];
        var username = _configuration["RabbitMQ:Username"];
        var password = _configuration["RabbitMQ:Password"];

        if (string.IsNullOrWhiteSpace(host))
        {
            throw new InvalidOperationException("RabbitMQ:Host não configurado");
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

        var body = Encoding.UTF8.GetBytes(payload);
        var props = channel.CreateBasicProperties();
        props.DeliveryMode = 2;
        props.Type = type;
        props.ContentType = "application/json";

        channel.BasicPublish(
            exchange: "propostas.events",
            routingKey: type,
            basicProperties: props,
            body: body);

        return Task.CompletedTask;
    }
}
