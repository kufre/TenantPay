
using NotificationService.Services.Email;
using NotificationService.Services.Email.Models;
using Shared.Events.NotificationService;
using Shared.Messaging.Interfaces;

namespace NotificationService.Handlers;


public class SendTransactionHandler(IEmailService _emailService, ILogger<SendVerificationCodeHandler> _logger) : IMessageHandler<SendTransactionAlertCommand>
{
  public async Task HandleAsync(SendTransactionAlertCommand message, CancellationToken cancellationToken = default)
  {
    try
    {
      _logger.LogInformation(
          "🔐 Processing SendVerificationCodeCommand for CustomerId: {CustomerId}, Type: {Type}",
          message.CustomerId.ToString(), "Account Activation"
      );
      var emailCommand = new SendEmailCommand
      {
        To = message.Email,
        Subject = "Transaction Notification",
        Body = $@"
        <html>
        <body>
            <h2>Transaction Alert</h2>
            <p>A transaction has occurred on your account.</p>
            <h3 style='color: #007bff; font-size: 24px;'>{message.Amount}</h3>
            <p>Date: {message.Date:yyyy-MM-dd HH:mm:ss} UTC</p>
            <p>Reference: {message.Reference}</p>

            <p>If you did not authorize this transaction, please contact support immediately.</p>
        </body>
        </html>
    ",
        IsHtml = true
      };

      var result = await _emailService.SendEmailAsync(emailCommand);
      if (!result.Success)
      {
        throw new Exception($"Failed to send verification email: {result.ErrorMessage}");
      }
      _logger.LogInformation("✅ Verification code sent successfully");
    }
    catch (Exception ex)
    {
      throw new Exception($"Failed to send verification email: {ex.Message}");
    }
  }
}
