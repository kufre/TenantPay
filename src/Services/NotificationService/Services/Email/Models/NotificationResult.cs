using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NotificationService.Services.Email.Model;

public class NotificationResult
{
  public bool Success { get; set; }
  public string? MessageId { get; set; }
  public string? ErrorMessage { get; set; }
  public DateTime SentAt { get; set; }

  public static NotificationResult Successful(string messageId)
  {
    return new NotificationResult
    {
      Success = true,
      MessageId = messageId,
      SentAt = DateTime.UtcNow
    };
  }

  public static NotificationResult Failed(string errorMessage)
  {
    return new NotificationResult
    {
      Success = false,
      ErrorMessage = errorMessage,
      SentAt = DateTime.UtcNow
    };
  }
}
