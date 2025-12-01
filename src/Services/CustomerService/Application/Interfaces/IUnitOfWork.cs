

namespace CustomerService.Application.Interfaces;

public interface IUnitOfWork
{
  ICustomerRepository CustomerRepository { get; }
  ICustomerKycRepository CustomerKycRepository { get; }
  Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
