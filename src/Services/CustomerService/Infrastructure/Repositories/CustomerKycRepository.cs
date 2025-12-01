
using CustomerService.Application.Interfaces;
using CustomerService.Domain.Entities;
using CustomerService.Infrastructure.Mapper;
using CustomerService.Infrastructure.Persistence;

namespace CustomerService.Infrastructure.Repositories;

public class CustomerKycRepository(ApplicationDbContext context) : ICustomerKycRepository
{

  public async Task AddAsync(CustomerKycEntity kyc, CancellationToken ct = default)
  {
    var kycInfo = kyc.ToEntity();
    await context.CustomerKycs.AddAsync(kycInfo, ct);
  }
  public Task<CustomerKycEntity?> FindByCustomerIdAsync(Guid customerId, CancellationToken ct)
  {
    throw new NotImplementedException();
  }
}
