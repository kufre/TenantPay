

namespace Shared.Events.NotificationService;

public class SendVerificationCodeCommand
{
  public Guid? CustomerId { get; set; }
  public string? Email { get; set; }
  public string? Password { get; set; }
  public string? VerificationCode { get; set; }
  public DateTime ExpiresAt { get; set; }
}
