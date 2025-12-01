
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Messaging.Interfaces;
using Shared.Messaging.Models;

namespace Shared.Messaging.Consumers;

public class GenericRabbitMQConsumer<TMessage, THandler> : BackgroundService
    where TMessage : class
    where THandler : IMessageHandler<TMessage>
{
  private readonly IConnection _connection;
  private readonly ILogger<GenericRabbitMQConsumer<TMessage, THandler>> _logger;
  private readonly IServiceProvider _serviceProvider;
  private readonly ConsumerConfig _config;
  private IModel _channel;

  public GenericRabbitMQConsumer(
      IConnection connection,
      ILogger<GenericRabbitMQConsumer<TMessage, THandler>> logger,
      IServiceProvider serviceProvider,
      ConsumerConfig config)
  {
    _connection = connection;
    _logger = logger;
    _serviceProvider = serviceProvider;
    _config = config;
  }

  protected override async Task ExecuteAsync(CancellationToken stoppingToken)
  {
    _channel = _connection.CreateModel();

    // Declare exchange and queue
    _channel.ExchangeDeclare(_config.ExchangeName, _config.ExchangeType, _config.Durable, autoDelete: false);
    _channel.QueueDeclare(_config.QueueName, _config.Durable, exclusive: false, autoDelete: false, arguments: null);
    _channel.QueueBind(_config.QueueName, _config.ExchangeName, _config.RoutingKey);

    _channel.BasicQos(prefetchSize: 0, prefetchCount: 1, global: false); // process 1 message at a time

    var consumer = new AsyncEventingBasicConsumer(_channel);
    consumer.Received += async (model, ea) =>
    {
      try
      {
        await ProcessMessageAsync(ea, stoppingToken);
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Unhandled exception in consumer.");
        _channel.BasicNack(ea.DeliveryTag, false, true);
      }
    };

    _channel.BasicConsume(queue: _config.QueueName, autoAck: false, consumer: consumer);

    _logger.LogInformation(
        "Consumer started for {MessageType} on queue: {QueueName}, routing key: {RoutingKey}",
        typeof(TMessage).Name,
        _config.QueueName,
        _config.RoutingKey
    );

    // Keep the service running until cancellation
    while (!stoppingToken.IsCancellationRequested)
    {
      await Task.Delay(1000, stoppingToken);
    }
  }

  private async Task ProcessMessageAsync(BasicDeliverEventArgs ea, CancellationToken cancellationToken)
  {
    var messageType = typeof(TMessage).Name;
    TMessage? message;
    try
    {
      var body = ea.Body.ToArray();
      var messageJson = Encoding.UTF8.GetString(body);
      message = JsonSerializer.Deserialize<TMessage>(messageJson);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Failed to deserialize {MessageType}", messageType);
      _channel.BasicNack(ea.DeliveryTag, false, false);
      return;
    }

    try
    {
      using var scope = _serviceProvider.CreateScope();
      var handler = scope.ServiceProvider.GetRequiredService<THandler>();
      await handler.HandleAsync(message, cancellationToken);
      _channel.BasicAck(ea.DeliveryTag, false);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error processing {MessageType}", messageType);
      _channel.BasicNack(ea.DeliveryTag, false, true);
    }
  }

  // public override Task StopAsync(CancellationToken cancellationToken)
  // {
  //   _channel?.Close();
  //   _logger.LogInformation("Consumer stopped for {MessageType}", typeof(TMessage).Name);
  //   return base.StopAsync(cancellationToken);
  // }

  public override void Dispose()
  {
    _channel?.Dispose();
    base.Dispose();
  }
}