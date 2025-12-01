
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using Shared.Messaging.Interfaces;

namespace Shared.Messaging.Publishers;

public class RabbitMQPublisher(IRabbitMqConnection connection, ILogger<RabbitMQPublisher> _logger) : IRabbitMQPublisher
{


  public async Task PublishAsync<T>(string exchangeName, string routingKey, T message)
  {
    try
    {
      using var channel = connection.Connection.CreateModel();

      channel.ExchangeDeclare(exchange: exchangeName, type: ExchangeType.Topic, durable: true, autoDelete: false);

      var json = JsonSerializer.Serialize(message);
      var body = Encoding.UTF8.GetBytes(json);

      var properties = channel.CreateBasicProperties();
      properties.Persistent = true;
      properties.ContentType = "application/json";
      properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
      channel.BasicPublish(exchange: exchangeName, routingKey: routingKey, basicProperties: properties, body: body);
      _logger.LogInformation("Published message to exchange: {Exchange}, routing key: {RoutingKey}",
                exchangeName,
                routingKey
              );
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error publishing message to RabbitMQ");
      throw;
    }
  }
}
