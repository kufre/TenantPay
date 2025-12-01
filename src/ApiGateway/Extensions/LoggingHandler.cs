using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiGateway.Extensions;

public class LoggingHandler : DelegatingHandler
{
  private readonly ILogger<LoggingHandler> _logger;

  public LoggingHandler(ILogger<LoggingHandler> logger)
  {
    _logger = logger;
  }

  protected override async Task<HttpResponseMessage> SendAsync(
      HttpRequestMessage request, CancellationToken cancellationToken)
  {
    // Log the incoming request
    _logger.LogInformation("Ocelot Request: {method} {url}", request.Method, request.RequestUri);

    if (request.Content != null)
    {
      var requestBody = await request.Content.ReadAsStringAsync();
      _logger.LogDebug("Request Body: {body}", requestBody);
    }

    // Call the next handler in the pipeline
    var response = await base.SendAsync(request, cancellationToken);

    // Log the response
    _logger.LogInformation("Ocelot Response: {statusCode}", response.StatusCode);

    if (response.Content != null)
    {
      var responseBody = await response.Content.ReadAsStringAsync();
      _logger.LogDebug("Response Body: {body}", responseBody);
    }

    return response;
  }
}
