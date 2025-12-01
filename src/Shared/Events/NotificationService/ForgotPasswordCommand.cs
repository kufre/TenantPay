

namespace Shared.Events.NotificationService;

public class ForgotPasswordCommand
{
  public Guid? CustomerId { get; set; }
  public string? Email { get; set; }
  public DateTime ExpiresAt { get; set; }
}
