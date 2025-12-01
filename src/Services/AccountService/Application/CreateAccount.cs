
using AccountService.Application.Interfaces;
using AccountService.Domain.Entities;
using Shared.Events.AccountService;
using Shared.Messaging.Interfaces;

namespace AccountService.Application;



public class CreateCustomerAccountHandler(IAccountRepository accountRepository, ILogger<CreateCustomerAccountHandler> _logger) : IMessageHandler<CreateCustomerAccountEvent>
{
  public async Task HandleAsync(CreateCustomerAccountEvent message, CancellationToken ct = default)
  {
    try
    {
      if (string.IsNullOrEmpty(message.AccountName) || string.IsNullOrEmpty(message.Currency)) return;
      var checkAccount = await accountRepository.FindAccount(message.AccountNumber, ct);
      if (checkAccount is not null) return;

      var validateAccount = AccountEntity.Create(message.AccountName, message.CustomerId, message.Currency);
      if (!validateAccount.IsSuccess) return;

      var account = validateAccount.Value;
      await accountRepository.CreateCustomerAccount(account, ct);
    }
    catch (Exception ex)
    {
      var messagea = ex.InnerException?.Message ?? ex.Message;
      _logger.LogError(ex, messagea);
    }
  }
}