
using AuthService.Domain;
using AuthService.Infrastructure.Mapper;
using AuthService.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Shared.Events.AuthService;
using Shared.Events.NotificationService;
using Shared.Messaging.Interfaces;

namespace AuthService.Application;


public class CreateCustomerUserHandler(UserManager<ApplicationUser> userManager,
SignInManager<ApplicationUser> signInManager, IRabbitMQPublisher _publisher,
ILogger<CreateCustomerUserHandler> _logger) : IMessageHandler<CreateCustomerUserEvent>
{
  public async Task HandleAsync(CreateCustomerUserEvent msg, CancellationToken cancellationToken = default)
  {
    _logger.LogInformation("Processing customer.created event for CustomerId: {CustomerId}", msg.CustomerId);
    try
    {
      if (string.IsNullOrWhiteSpace(msg.FirstName) || string.IsNullOrWhiteSpace(msg.LastName) || string.IsNullOrWhiteSpace(msg.Email)) return;

      var userTask = UserEntity.Create(msg.CustomerId, msg.FirstName, msg.LastName, msg.Email);
      if (!userTask.IsSuccess)
      {
        _logger.LogInformation("Error Creating User for CustomerId: {CustomerId} {messeage}", msg.CustomerId, userTask.Error);
        return;
      }
      var user = userTask.Value;

      var defaultPassword = user.DefautPassword;
      _logger.LogInformation("Password: {CustomerId} {messeage}", msg.CustomerId, defaultPassword);

      var createUser = await userManager.CreateAsync(user.ToEntity(), defaultPassword);
      if (!createUser.Succeeded)
      {
        _logger.LogInformation("Error Creating User for CustomerId: {CustomerId} {messeage}", msg.CustomerId, createUser.Errors);
        return;
      }

      var verificationEvnt = new SendVerificationCodeCommand
      {
        CustomerId = user.CustomerId,
        Email = user.Email,
        VerificationCode = user.ActivationCode,
      };
      await _publisher.PublishAsync(exchangeName: "user.exchange", routingKey: "user.verification", message: verificationEvnt);
      _logger.LogInformation(
          "Published verification.code.send for CustomerId: {CustomerId}",
          msg.CustomerId
      );
    }
    catch (Exception ex)
    {

      _logger.LogInformation(
          "Error Published verification.code.send for CustomerId: {CustomerId} {messeage}",
          msg.CustomerId, ex.Message);
    }
  }

}



