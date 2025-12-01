
using CustomerService.Application.Interfaces;
using CustomerService.Infrastructure.Persistence;

namespace CustomerService.Infrastructure.Repositories;

public class UnitOfWork(
    ApplicationDbContext context,
    ICustomerRepository customerRepository,
    ICustomerKycRepository customerKycRepository
) : IUnitOfWork
{

  public ICustomerRepository CustomerRepository => customerRepository ?? new CustomerRepository(context);
  public ICustomerKycRepository CustomerKycRepository => customerKycRepository ?? new CustomerKycRepository(context);
  public Task<int> SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
  public void Dispose() => context.Dispose();
}
