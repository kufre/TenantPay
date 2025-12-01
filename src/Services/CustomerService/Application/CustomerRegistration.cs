

using CustomerService.Application.Dto;
using CustomerService.Application.Interfaces;
using CustomerService.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Common;
using Shared.Events.AccountService;
using Shared.Events.AuthService;
using Shared.Messaging.Interfaces;
using static CustomerService.Application.CustomerRegistration;

namespace CustomerService.Application;



[ApiController]
[Route("api/v1/Customers/Registration")]
[ApiExplorerSettings(GroupName = "Customer")]
[Produces("application/json")]
public class RegistrationController(IMediator mediator) : ControllerBase
{
  [HttpPost]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> Registration([FromBody] CreateCustomerRequest request)
  {
    var command = new CustomerRegistrationCommand(request);
    var result = await mediator.Send(command);
    if (!result.IsSuccess) return BadRequest(ApiResponse<object>.BadRequest(result.Error!));
    return Ok(ApiResponse<object>.Ok(result.Value));
  }
}
public static class CustomerRegistration
{
  public record CustomerRegistrationCommand(CreateCustomerRequest Command) : IRequest<Result<CustomerResponse>>;

  internal sealed class Handler(ICustomerRepository customerRepo, ICustomerKycRepository customerKycRepo, IUnitOfWork unitOfWork, ILogger<Handler> logger, IRabbitMQPublisher _publisher) : IRequestHandler<CustomerRegistrationCommand, Result<CustomerResponse>>
  {
    public async Task<Result<CustomerResponse>> Handle(CustomerRegistrationCommand request, CancellationToken ct)
    {
      try
      {
        var cmd = request.Command;
        var checkDuplicated = await customerRepo.CheckDuplicate(cmd.Email, ct);
        if (checkDuplicated)
          return Result<CustomerResponse>.Failure($"Customer with {cmd.Email} already exist ");

        var validateCustomer = CustomerEntity.Create(cmd.CustomerType, cmd.BusinessName, cmd.Email, cmd.PhoneNo, cmd.Address);
        if (!validateCustomer.IsSuccess) return Result<CustomerResponse>.Failure(validateCustomer.Error);

        var newCustomer = validateCustomer.Value;

        var validateCustomerKyc = CustomerKycEntity.Create(newCustomer, cmd.FirstName, cmd.LastName, cmd.IdType, cmd.IdNumber, cmd.Country);
        if (!validateCustomerKyc.IsSuccess) return Result<CustomerResponse>.Failure(validateCustomer.Error);

        var customerKyc = validateCustomerKyc.Value;

        await customerRepo.AddAsync(newCustomer, ct);
        await customerKycRepo.AddAsync(customerKyc, ct);
        await unitOfWork.SaveChangesAsync(ct);

        var createUserEvnt = new CreateCustomerUserEvent
        {
          CustomerId = newCustomer.Id,
          FirstName = cmd.FirstName,
          LastName = cmd.LastName,
          Email = cmd.Email,
          PhoneNo = cmd.PhoneNo
        };
        var createUserAccountEvnt = new CreateCustomerAccountEvent
        {
          CustomerId = newCustomer.Id,
          AccountName = cmd.BusinessName,
          AccountType = "Current Account",
          Status = "Active",
          Currency = cmd.Country,
          IsActive = true,
        };

        await _publisher.PublishAsync(exchangeName: "customer.exchange", routingKey: "customer.created", message: createUserEvnt);
        await _publisher.PublishAsync(exchangeName: "account.exchange", routingKey: "open.account", message: createUserAccountEvnt);

        var response = new CustomerResponse(newCustomer.Id, cmd.BusinessName, cmd.CustomerType, cmd.Email, cmd.PhoneNo, new CustomerKycResponse(customerKyc.Id, customerKyc.FirstName));
        return Result<CustomerResponse>.Success(response);
      }
      catch (Exception ex)
      {
        var message = ex.InnerException?.Message ?? ex.Message;
        logger.LogError(ex, message);
        return Result<CustomerResponse>.Failure(message);
        // reaise error event
      }
    }
  }
}
