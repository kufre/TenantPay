using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shared.Messaging.Connection;

public class RabbitMqSettings
{
  public string HostName { get; set; } = "";
  public int Port { get; set; } = 5672;
  public string UserName { get; set; } = "";
  public string Password { get; set; } = "";
  public string VirtualHost { get; set; } = "/";
}
