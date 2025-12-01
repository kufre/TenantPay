
namespace Shared.Messaging.Interfaces;

public interface IRabbitMQPublisher
{
  Task PublishAsync<T>(string exchangeName, string routingKey, T message);
}
