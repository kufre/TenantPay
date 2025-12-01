

namespace Shared.Messaging.Models;

public class ConsumerConfig
{
  public string QueueName { get; set; } = string.Empty;
  public string ExchangeName { get; set; } = string.Empty;
  public string RoutingKey { get; set; } = string.Empty;
  public string ExchangeType { get; set; } = RabbitMQ.Client.ExchangeType.Topic;
  public bool Durable { get; set; } = true;
  public ushort PrefetchCount { get; set; } = 1;
  public bool AutoDelete { get; set; } = false;
  public bool Exclusive { get; set; } = false;
}
