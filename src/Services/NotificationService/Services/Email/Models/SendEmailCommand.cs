

namespace NotificationService.Services.Email.Models;

public class SendEmailCommand
{
  public string? To { get; set; }
  public string? Subject { get; set; }
  public string? Body { get; set; }
  public string? From { get; set; }
  public string? Cc { get; set; }
  public string? Bcc { get; set; }
  public bool IsHtml { get; set; } = true;
  public Dictionary<string, string>? Metadata { get; set; }
}
