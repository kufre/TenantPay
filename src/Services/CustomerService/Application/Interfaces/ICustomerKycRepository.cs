

using CustomerService.Domain.Entities;

namespace CustomerService.Application.Interfaces;

public interface ICustomerKycRepository
{
  Task AddAsync(CustomerKycEntity kyc, CancellationToken ct = default);
  Task<CustomerKycEntity?> FindByCustomerIdAsync(Guid customerId, CancellationToken ct);
}
