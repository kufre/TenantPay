
using NotificationService.Services.Email;
using NotificationService.Services.Email.Models;
using Shared.Events.NotificationService;
using Shared.Messaging.Interfaces;

namespace NotificationService.Handlers;

public class UserLoginNotificationHandler(IEmailService _emailService, ILogger<SendVerificationCodeHandler> _logger) : IMessageHandler<SendLoginCommand>
{
  public async Task HandleAsync(SendLoginCommand message, CancellationToken cancellationToken = default)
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
        Subject = "Login Notification",
        Body = $@"
        <html>
        <body style='font-family: Arial, sans-serif;'>
            <h2>Hello, {message.Email}</h2>
            <p>A login attempt was made to your account.</p>
            <p>Time <strong>{message.ExpiresAt:yyyy-MM-dd HH:mm:ss} UTC</strong>.</p>
            <p>If this was not you, please secure your account immediately and ignore this email.</p>
            <br/>
            <p>Thank you,</p>
            <p><strong>Security Team</strong></p>
        </body>
        </html>",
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
