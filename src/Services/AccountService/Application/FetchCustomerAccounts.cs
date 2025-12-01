
using System.Text.Json;
using AccountService.Application.Dto;
using AccountService.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Common;
using static AccountService.Application.FetchCustomerAccount;
using static AccountService.Application.FetchCustomerAccounts;

namespace AccountService.Application;

[ApiController]
[Route("api/v1/Accounts")]
[ApiExplorerSettings(GroupName = "Account")]
[Produces("application/json")]
public class FetchCustomersAccountController(IMediator mediator) : ControllerBase
{
  [HttpGet()]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> FetchCustomers()
  {
    var command = new FetchCustomerAccountsQuery();
    var result = await mediator.Send(command);
    if (!result.IsSuccess) return BadRequest(ApiResponse<object>.BadRequest(result.Error!));
    return Ok(ApiResponse<object>.Ok(result.Value));
  }
}
public static class FetchCustomerAccounts
{
  public class FetchCustomerAccountsQuery() : IRequest<Result<List<CustomerAccountResponse>>>
  {

  }
  internal sealed class Handler(IAccountRepository _accountRepository, ILogger<Handler> logger) : IRequestHandler<FetchCustomerAccountsQuery, Result<List<CustomerAccountResponse>>>
  {
    public async Task<Result<List<CustomerAccountResponse>>> Handle(FetchCustomerAccountsQuery request, CancellationToken ct)
    {
      try
      {
        logger.LogInformation("Fetching accounts for customer:");

        var customerAccount = await _accountRepository.FetchAccounts(ct);

        if (customerAccount is null || !customerAccount.Any()) return Result<List<CustomerAccountResponse>>.Failure("not account found");

        logger.LogInformation("Fetch result: {@result}", customerAccount);

        var response = customerAccount!.Select(ctx => new CustomerAccountResponse(ctx.AccountName, ctx.AccountNumber, 0, ctx.Currency)).ToList();
        return Result<List<CustomerAccountResponse>>.Success(response);
      }
      catch (Exception ex)
      {
        logger.LogError(ex, "Error occurred while fetching accounts for CustomerId {id}", Guid.NewGuid());
        return Result<List<CustomerAccountResponse>>.Failure(ex.Message);
        // reaise error event
      }
    }
  }
}
