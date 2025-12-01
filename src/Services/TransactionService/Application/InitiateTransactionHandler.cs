
using Shared.Enums;
using Shared.Events.NotificationService;
using Shared.Events.TransactionService;
using Shared.Messaging.Interfaces;
using Shared.ValueObject;
using TransactionService.Application.Interfaces;
using TransactionService.Domain.Entities;

namespace TransactionService.Application;


public class InitiateTransactionHandler(ITransactionRepository _transactionRepo, IUnitOfWork unitOfWork, ILogger<InitiateTransactionHandler> _logger, IRabbitMQPublisher _publisher) : IMessageHandler<InitiatedTransactionEvent>
{
  public async Task HandleAsync(InitiatedTransactionEvent message, CancellationToken ct = default)
  {
    try
    {
      var cmd = message;
      var moneyValidation = Money.Create(cmd.Amount!.Value, cmd.Currency!).Value;
      var transactionTask = TransactionEntity.Create(cmd.CustomerId, cmd.AccountId, cmd.AccountNo,
      cmd.AccountName, moneyValidation, cmd.CorrelationId, cmd.Narration, cmd.Reference, cmd.TransactionType, nameof(TransStatus.Pending));

      if (!transactionTask.IsSuccess) return;

      var transaction = transactionTask.Value;

      var debitLedger = LedgerEntity.Create(cmd.CustomerId, transaction.Id, cmd.AccountId, cmd.AccountNo,
      cmd.AccountName, nameof(EntryType.Debit), cmd.Amount, cmd.CorrelationId, cmd.Narration);

      if (!debitLedger.IsSuccess) return;

      var creditLedger = LedgerEntity.Create(cmd.CustomerId, transaction.Id, cmd.DestinationAccountId, cmd.DestinationAccountNo,
      cmd.DestinationAccountName, nameof(EntryType.Credit), cmd.Amount, cmd.CorrelationId, cmd.Narration);

      if (!creditLedger.IsSuccess) return;

      transaction.AddLedger(debitLedger.Value);
      transaction.AddLedger(creditLedger.Value);
      await _transactionRepo.AddAsync(transaction, ct);
      await unitOfWork.SaveChangesAsync(ct);

      var transactionAlet = new SendTransactionAlertCommand
      {
        AccountNumber = cmd.AccountNo,
        Amount = moneyValidation.Amount,
      };
      await _publisher.PublishAsync(exchangeName: "transaction.exchange", routingKey: "transaction.completed", message: new { });
      await _publisher.PublishAsync(exchangeName: "Notification.exchange", routingKey: "transaction.notification", message: transactionAlet);
    }
    catch (Exception ex)
    {
      var messagea = ex.InnerException?.Message ?? ex.Message;
      _logger.LogError(ex, messagea);
    }
  }
}
