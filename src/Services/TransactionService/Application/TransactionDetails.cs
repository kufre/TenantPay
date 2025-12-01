using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Common;
using TransactionService.Application.Dto;
using TransactionService.Application.Interfaces;
using static TransactionService.Application.TransactionDetails;

namespace TransactionService.Application;

[ApiController]
[Route("api/v1/Transactions")]
[ApiExplorerSettings(GroupName = "Transaction")]
[Produces("application/json")]
public class TransactionDetailsController(IMediator mediator) : ControllerBase
{
  [HttpGet("{transactionId}")]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> Transactions(string transactionId)
  {
    var command = new TransactionDetailQuery(transactionId, "");
    var result = await mediator.Send(command);
    if (!result.IsSuccess) return BadRequest(ApiResponse<object>.BadRequest(result.Error!));
    return Ok(ApiResponse<object>.Ok(result.Value));
  }
}
public static class TransactionDetails
{
  public class TransactionDetailQuery(string transactionId, string customerId) : IRequest<Result<TransactionResponse>>
  {
    public Guid TransactionId { get; } = Guid.Parse(transactionId);
    public Guid CustomerId { get; } = Guid.Parse("8ce8dec2-eb43-4784-99c8-e378c31aaf54");
  }
  internal sealed class Handler(ITransactionRepository transactionRepository, ILogger<Handler> logger) : IRequestHandler<TransactionDetailQuery, Result<TransactionResponse>>
  {
    public async Task<Result<TransactionResponse>> Handle(TransactionDetailQuery request, CancellationToken ct)
    {
      try
      {
        var cmd = request;
        var entity = await transactionRepository.FetchTransactionHistory(cmd.TransactionId, cmd.CustomerId, ct);
        if (entity is null) return Result<TransactionResponse>.Failure("No transaction found");
        var transactionResponse = new TransactionResponse(entity.Id, entity.AccountNo, entity.AccountName, entity.BeneficiaryAccountName, entity.BeneficiaryAccountNo, entity.Amount);
        return Result<TransactionResponse>.Success(transactionResponse);
      }
      catch (Exception ex)
      {
        var message = ex.InnerException?.Message ?? ex.Message;
        logger.LogError(ex, message);
        return Result<TransactionResponse>.Failure(message);
      }
    }
  }
}
