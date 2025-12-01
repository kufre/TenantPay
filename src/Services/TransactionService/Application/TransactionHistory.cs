
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Common;
using TransactionService.Application.Dto;
using static TransactionService.Application.Interfaces.TransactionHistory;

namespace TransactionService.Application.Interfaces;

[ApiController]
[Route("api/v1/Transactions")]
[ApiExplorerSettings(GroupName = "Transaction")]
[Produces("application/json")]
public class TransactionHistoryController(IMediator mediator) : ControllerBase
{
  [HttpGet]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> Transactions(string transactionId)
  {
    var command = new TransactionHistoriesQuery(transactionId);
    var result = await mediator.Send(command);
    if (!result.IsSuccess) return BadRequest(ApiResponse<object>.BadRequest(result.Error));
    return Ok(ApiResponse<object>.Ok(result.Value));
  }
}
public static class TransactionHistory
{
  public class TransactionHistoriesQuery(string customerId) : IRequest<Result<List<TransactionResponse>>>
  {
    public Guid CustomerId { get; } = Guid.Parse(customerId);
  }
  internal sealed class Handler(ITransactionRepository transactionRepository, ILogger<Handler> logger) : IRequestHandler<TransactionHistoriesQuery, Result<List<TransactionResponse>>>
  {
    public async Task<Result<List<TransactionResponse>>> Handle(TransactionHistoriesQuery request, CancellationToken ct)
    {
      try
      {
        var cmd = request;
        var transaction = await transactionRepository.FetchTransactionHistories(cmd.CustomerId, ct);
        if (!transaction.Any()) return Result<List<TransactionResponse>>.Failure("No transaction found");

        var response = transaction.Select(entity => new TransactionResponse(entity.Id, entity.AccountNo, entity.AccountName, entity.BeneficiaryAccountName, entity.BeneficiaryAccountNo, entity.Amount)).ToList();
        return Result<List<TransactionResponse>>.Success(response);
      }
      catch (Exception ex)
      {
        var message = ex.InnerException?.Message ?? ex.Message;
        logger.LogError(ex, message);
        return Result<List<TransactionResponse>>.Failure(message);
        // reaise error event
      }
    }
  }
}
