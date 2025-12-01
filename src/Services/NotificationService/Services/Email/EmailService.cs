
using NotificationService.Services.Email.Model;
using NotificationService.Services.Email.Models;

namespace NotificationService.Services.Email;

public class EmailService : IEmailService
{
  private readonly ILogger<EmailService> _logger;
  private readonly IConfiguration _configuration;
  // Install: dotnet add package SendGrid
  // private readonly SendGridClient _sendGridClient;

  public EmailService(
      ILogger<EmailService> logger,
      IConfiguration configuration)
  {
    _logger = logger;
    _configuration = configuration;

    // Initialize SendGrid client
    // var apiKey = configuration["SendGrid:ApiKey"];
    // _sendGridClient = new SendGridClient(apiKey);
  }

  public async Task<NotificationResult> SendEmailAsync(SendEmailCommand command)
  {
    try
    {
      _logger.LogInformation("Sending email to {To} with subject: {Subject}", command.To, command.Subject);

      // ===== REAL IMPLEMENTATION WITH SENDGRID =====
      /*
      var from = new EmailAddress(
          command.From ?? _configuration["SendGrid:FromEmail"],
          _configuration["SendGrid:FromName"]
      );

      var to = new EmailAddress(command.To);

      var msg = MailHelper.CreateSingleEmail(
          from,
          to,
          command.Subject,
          command.IsHtml ? null : command.Body,
          command.IsHtml ? command.Body : null
      );

      // Add CC if provided
      if (!string.IsNullOrEmpty(command.Cc))
      {
          msg.AddCc(new EmailAddress(command.Cc));
      }

      // Add BCC if provided
      if (!string.IsNullOrEmpty(command.Bcc))
      {
          msg.AddBcc(new EmailAddress(command.Bcc));
      }

      var response = await _sendGridClient.SendEmailAsync(msg);

      if (response.IsSuccessStatusCode)
      {
          _logger.LogInformation("✅ Email sent successfully to {To}", command.To);
          return NotificationResult.Successful(response.Headers.GetValues("X-Message-Id").FirstOrDefault());
      }
      else
      {
          var body = await response.Body.ReadAsStringAsync();
          _logger.LogError("❌ Failed to send email: {StatusCode} - {Body}", response.StatusCode, body);
          return NotificationResult.Failed($"SendGrid error: {response.StatusCode}");
      }
      */

      // ===== MOCK IMPLEMENTATION FOR TESTING =====
      await Task.Delay(500); // Simulate network delay

      var messageId = Guid.NewGuid().ToString();
      _logger.LogInformation("✅ Email sent successfully to {To} (MessageId: {MessageId})", command.To, messageId);

      return NotificationResult.Successful(messageId);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "❌ Error sending email to {To}", command.To);
      return NotificationResult.Failed(ex.Message);
    }
  }
}
