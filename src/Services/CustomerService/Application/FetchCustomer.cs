
using CustomerService.Application.Dto;
using CustomerService.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Common;
using static CustomerService.Application.FetchCustomer;

namespace CustomerService.Application;


[ApiController]
[Route("api/v1/Customers")]
[ApiExplorerSettings(GroupName = "Customer")]
[Produces("application/json")]
public class FetchCustomerController(IMediator mediator) : ControllerBase
{
  [HttpGet("{customerId}")]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> FetchCustomers(string customerId)
  {
    var command = new FetchCustomerQuery(customerId);
    var result = await mediator.Send(command);
    if (!result.IsSuccess) return BadRequest(ApiResponse<object>.BadRequest(result.Error!));
    return Ok(ApiResponse<object>.Ok(result.Value));
  }
}
public static class FetchCustomer
{
  public class FetchCustomerQuery(string customerId) : IRequest<Result<CustomerAccountResponse>>
  {
    public Guid CustomerId { get; } = Guid.Parse(customerId);
  }
  internal sealed class Handler(ICustomerRepository customerRepo, IAccountService accountService, ILogger<Handler> logger) : IRequestHandler<FetchCustomerQuery, Result<CustomerAccountResponse>>
  {
    public async Task<Result<CustomerAccountResponse>> Handle(FetchCustomerQuery request, CancellationToken ct)
    {
      try
      {
        var customer = await customerRepo.FetchCustomer(request.CustomerId, ct);
        if (customer is null) return Result<CustomerAccountResponse>.Failure("Invalid customer id");

        var result = await accountService.FetchCustomerAccount(request.CustomerId);
        if (!result.success) return Result<CustomerAccountResponse>.Failure(result.message);

        var response = new CustomerAccountResponse(customer!.Id, customer.BusinessName, customer.BusinessName, customer.Email, customer.PhoneNo, result.data);
        return Result<CustomerAccountResponse>.Success(response);
      }
      catch (Exception ex)
      {
        var message = ex.InnerException?.Message ?? ex.Message;
        logger.LogError(ex, message);
        return Result<CustomerAccountResponse>.Failure(message);
      }
    }
  }
}
