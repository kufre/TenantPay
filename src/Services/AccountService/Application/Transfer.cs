using AccountService.Application.Dto;
using AccountService.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Common;
using Shared.Events.TransactionService;
using Shared.Messaging.Interfaces;
using Shared.ValueObject;
using static AccountService.Application.Transfer;

namespace AccountService.Application;

[ApiController]
[Route("api/v1/Accounts/Transfer")]
[ApiExplorerSettings(GroupName = "Account")]
[Produces("application/json")]
public class AccountDepositController(IMediator mediator) : ControllerBase
{
  [HttpPost]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> Authentication([FromBody] TransferAccountRequest request)
  {
    var command = new TransferCommand(request, Guid.Empty);
    var result = await mediator.Send(command);
    if (!result.IsSuccess) return BadRequest(ApiResponse<object>.BadRequest(result.Error!));
    return Ok(ApiResponse<object>.Ok(result.Value));
  }
}
public static class Transfer
{
  public record TransferCommand(TransferAccountRequest Command, Guid CustomerId) : IRequest<Result<TransferResponse>>;
  internal sealed class Handler(IAccountRepository _accountRepository, ILogger<Handler> logger, IRabbitMQPublisher _publisher) : IRequestHandler<TransferCommand, Result<TransferResponse>>
  {
    public async Task<Result<TransferResponse>> Handle(TransferCommand request, CancellationToken ct)
    {
      try
      {
        var cmd = request.Command;

        var sender = await _accountRepository.ValidateCustomerAccount(cmd.SourcAccounte, cmd.CustomerId, ct);
        var receiver = await _accountRepository.FindAccount(cmd.DestinationAccount, ct);

        if (sender is null || receiver is null)
          return Result<TransferResponse>.Failure("One or both accounts not found");

        if (sender.Balance!.Currency != receiver.Balance!.Currency)
          return Result<TransferResponse>.Failure("Currency mismatch");

        var validateAmount = Money.Create(cmd.Amount, cmd.Currency);
        if (!validateAmount.IsSuccess) return Result<TransferResponse>.Failure(validateAmount.Error);

        var debitResult = sender.Debit(validateAmount.Value);
        if (!debitResult.IsSuccess)
          return Result<TransferResponse>.Failure(debitResult.Error);

        var creditResult = receiver.Credit(validateAmount.Value);
        if (!creditResult.IsSuccess)
          return Result<TransferResponse>.Failure(creditResult.Error);

        await _accountRepository.Update(creditResult.Value, ct);
        await _accountRepository.Update(debitResult.Value, ct);

        var createUserEvnt = new InitiatedTransactionEvent
        {
          CustomerId = sender.CustomerId,
          AccountId = sender.Id,
          DestinationAccountId = receiver.Id,
          Reference = Guid.NewGuid().ToString(),
          AccountNo = sender.AccountNumber,
          AccountName = sender.AccountName,
          DestinationAccountNo = receiver.AccountNumber,
          DestinationAccountName = receiver.AccountName,
          Amount = cmd.Amount,
          Currency = cmd.Currency,
          Narration = cmd.Narration,
          CorrelationId = Guid.NewGuid().ToString(),
        };

        await _publisher.PublishAsync(exchangeName: "transaction.exchange", routingKey: "transaction.created", message: createUserEvnt);
        var response = new TransferResponse(sender.Id);
        return Result<TransferResponse>.Success(response);
      }
      catch (Exception ex)
      {
        var message = ex.InnerException?.Message ?? ex.Message;
        logger.LogError(ex, message);
        return Result<TransferResponse>.Failure(message);
      }
    }
  }
}