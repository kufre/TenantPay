
using NotificationService.Services.Email;
using NotificationService.Services.Email.Models;
using Shared.Events.NotificationService;
using Shared.Messaging.Interfaces;

namespace NotificationService.Handlers;

public class SendVerificationCodeHandler(IEmailService _emailService, ILogger<SendVerificationCodeHandler> _logger) : IMessageHandler<SendVerificationCodeCommand>
{
  public async Task HandleAsync(SendVerificationCodeCommand message, CancellationToken cancellationToken = default)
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
        Subject = "Your Verification Code",
        Body = $@"
          <html>
          <body>
              <h2>Verification Code</h2>
              <p>Your verification code is:</p>
              <h1 style='color: #007bff; font-size: 32px;'>{message.VerificationCode}</h1>
              <p>This code will expire at {message.ExpiresAt:yyyy-MM-dd HH:mm:ss} UTC</p>
              <p>If you didn't request this code, please ignore this email.</p>
          </body>
          </html> ",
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
