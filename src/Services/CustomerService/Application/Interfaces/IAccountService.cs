
using CustomerService.Application.Dto;

namespace CustomerService.Application.Interfaces;

public interface IAccountService
{
  Task<AccountServiceResponse> FetchCustomerAccount(Guid customerId);
}
