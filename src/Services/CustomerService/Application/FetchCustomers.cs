
using CustomerService.Application.Dto;
using CustomerService.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Common;
using static CustomerService.Application.FetchCustomers;

namespace CustomerService.Application;

[ApiController]
[Route("api/v1/Customers")]
[ApiExplorerSettings(GroupName = "Customer")]
[Produces("application/json")]
public class FetchCustomersController(IMediator mediator) : ControllerBase
{
  [HttpGet]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> FetchCustomers()
  {
    var command = new FetchCustomersQuery();
    var result = await mediator.Send(command);
    if (!result.IsSuccess) return BadRequest(ApiResponse<object>.BadRequest(result.Error!));
    return Ok(ApiResponse<object>.Ok(result.Value));
  }
}
public static class FetchCustomers
{
  public class FetchCustomersQuery() : IRequest<Result<List<CustomerNoKycResponse>>>
  {

  }
  internal sealed class Handler(ICustomerRepository customerRepo, ILogger<Handler> logger) : IRequestHandler<FetchCustomersQuery, Result<List<CustomerNoKycResponse>>>
  {
    public async Task<Result<List<CustomerNoKycResponse>>> Handle(FetchCustomersQuery request, CancellationToken ct)
    {
      try
      {
        var customerlist = await customerRepo.FetchCustomers(ct);
        var response = customerlist.Select(entity => new CustomerNoKycResponse(entity.Id, entity.BusinessName, entity.BusinessName, entity.Email, entity.PhoneNo)).ToList();
        return Result<List<CustomerNoKycResponse>>.Success(response);
      }
      catch (Exception ex)
      {
        var message = ex.InnerException?.Message ?? ex.Message;
        logger.LogError(ex, message);
        return Result<List<CustomerNoKycResponse>>.Failure(message);
        // reaise error event
      }
    }
  }
}
