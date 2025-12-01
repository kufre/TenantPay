
using System.Text.Json;
using AccountService.Application.Dto;
using AccountService.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Common;
using static AccountService.Application.FetchCustomerAccount;

namespace AccountService.Application;

[ApiController]
[Route("api/v1/Accounts")]
[ApiExplorerSettings(GroupName = "Account")]
[Produces("application/json")]
public class FetchCustomerAccountController(IMediator mediator) : ControllerBase
{
  [HttpGet("{customerId}/Customer")]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> FetchCustomer(string customerId)
  {
    var command = new FetchCustomerAccountQuery(customerId);
    var result = await mediator.Send(command);
    if (!result.IsSuccess) return BadRequest(ApiResponse<object>.BadRequest(result.Error!));
    return Ok(ApiResponse<object>.Ok(result.Value));
  }
}
public static class FetchCustomerAccount
{
  public class FetchCustomerAccountQuery(string customerId) : IRequest<Result<List<CustomerAccountResponse>>>
  {
    public Guid CustomerId { get; } = Guid.Parse(customerId);
  }
  internal sealed class Handler(IAccountRepository _accountRepository, ILogger<Handler> logger) : IRequestHandler<FetchCustomerAccountQuery, Result<List<CustomerAccountResponse>>>
  {
    public async Task<Result<List<CustomerAccountResponse>>> Handle(FetchCustomerAccountQuery request, CancellationToken ct)
    {
      try
      {
        logger.LogInformation("Fetching accounts for customer: {id}", request.CustomerId);

        var customerAccount = await _accountRepository.FetchRelatedAccount(request.CustomerId, ct);

        if (customerAccount is null || !customerAccount.Any()) return Result<List<CustomerAccountResponse>>.Failure("not account found");

        logger.LogInformation("Fetch result: {@result}", customerAccount);


        var response = customerAccount!.Select(ctx => new CustomerAccountResponse(ctx.AccountName, ctx.AccountNumber, 0, ctx.Currency)).ToList();
        return Result<List<CustomerAccountResponse>>.Success(response);
      }
      catch (Exception ex)
      {
        logger.LogError(ex, "Error occurred while fetching accounts for CustomerId {id}", request.CustomerId);
        return Result<List<CustomerAccountResponse>>.Failure(ex.Message);
        // reaise error event
      }
    }
  }
}
