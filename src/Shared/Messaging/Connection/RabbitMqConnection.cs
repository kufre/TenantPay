using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using Shared.Messaging.Interfaces;

namespace Shared.Messaging.Connection;

public class RabbitMqConnection : IRabbitMqConnection, IDisposable
{
  private readonly ILogger<RabbitMqConnection> _logger;
  private IConnection? _connection;

  IConnection IRabbitMqConnection.Connection => _connection!;

  public RabbitMqConnection(ILogger<RabbitMqConnection> logger)
  {
    _logger = logger;
    InitializeConnection();
  }

  private void InitializeConnection()
  {
    try
    {
      var hostname = Environment.GetEnvironmentVariable("RabbitMQ__HostName") ?? "rabbitmq";
      var username = Environment.GetEnvironmentVariable("RabbitMQ__UserName") ?? "guest";
      var password = Environment.GetEnvironmentVariable("RabbitMQ__Password") ?? "guest";
      var factory = new ConnectionFactory
      {
        HostName = hostname,
        UserName = username,
        Password = password
      };

      _connection = factory.CreateConnection();
      _logger.LogInformation("Successfully connected to RabbitMQ at {Hostname}", hostname);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Failed to connect to RabbitMQ");
      throw;
    }
  }

  public void Dispose()
  {
    _connection?.Dispose();
  }
}
