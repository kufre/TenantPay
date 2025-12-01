
using CustomerService.Domain.Entities;

namespace CustomerService.Application.Interfaces;

public interface ICustomerRepository
{
  Task AddAsync(CustomerEntity customer, CancellationToken ct = default);
  Task<CustomerEntity?> FindByEmailAsync(string userNameOrEmail, CancellationToken ct);
  Task<List<CustomerEntity>> FetchCustomers(CancellationToken ct);
  Task<CustomerEntity?> FetchCustomer(Guid id, CancellationToken ct);
  Task<bool> CheckDuplicate(string email, CancellationToken ct);
}
