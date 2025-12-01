
using NotificationService.Services.Email.Model;
using NotificationService.Services.Email.Models;

namespace NotificationService.Services.Email;

public interface IEmailService
{
  Task<NotificationResult> SendEmailAsync(SendEmailCommand command);
}
