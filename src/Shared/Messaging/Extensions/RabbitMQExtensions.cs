using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using Shared.Messaging.Connection;
using Shared.Messaging.Consumers;
using Shared.Messaging.Interfaces;
using Shared.Messaging.Models;
using Shared.Messaging.Publishers;
using RabbitMQConnection = RabbitMQ.Client.IConnection;

namespace Shared.Messaging.Extensions;

public static class RabbitMQExtensions
{
  public static IServiceCollection AddRabbitMQ(this IServiceCollection services, IConfiguration configuration)
  {

    services.AddSingleton<RabbitMQConnection>(sp =>
    {
      var rabbitMqSettings = configuration.GetSection("RabbitMQ").Get<RabbitMqSettings>();

      var factory = new ConnectionFactory()
      {
        // HostName = configuration["RabbitMQ:HostName"] ?? "localhost",
        // Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
        // UserName = configuration["RabbitMQ:UserName"] ?? "guest",
        // Password = configuration["RabbitMQ:Password"] ?? "guest",
        // VirtualHost = configuration["RabbitMQ:VirtualHost"] ?? "/",
        // DispatchConsumersAsync = true
        HostName = rabbitMqSettings?.HostName,
        Port = rabbitMqSettings!.Port,
        UserName = rabbitMqSettings.UserName,
        Password = rabbitMqSettings.Password,
        VirtualHost = rabbitMqSettings.VirtualHost,
        DispatchConsumersAsync = true
      };

      return factory.CreateConnection();
    });
    services.AddSingleton<IRabbitMqConnection, RabbitMqConnection>();
    services.AddSingleton<IRabbitMQPublisher, RabbitMQPublisher>();
    return services;
  }

  public static IServiceCollection AddRabbitMQConsumer<TMessage, THandler>(
        this IServiceCollection services,
        string queueName,
        string exchangeName,
        string routingKey,
        string exchangeType = "topic")
        where TMessage : class
        where THandler : class, IMessageHandler<TMessage>
  {
    services.AddScoped<THandler>();

    var config = new ConsumerConfig
    {
      QueueName = queueName,
      ExchangeName = exchangeName,
      RoutingKey = routingKey,
      ExchangeType = exchangeType
    };

    services.AddSingleton(config);
    services.AddHostedService<GenericRabbitMQConsumer<TMessage, THandler>>();
    return services;
  }
}
