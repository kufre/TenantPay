
using AccountService.Domain.Entities;

namespace AccountService.Application.Interfaces;

public interface IAccountRepository
{
  Task CreateCustomerAccount(AccountEntity account, CancellationToken ct = default);
  Task<AccountEntity?> ValidateCustomerAccount(string? accountNo, Guid CustomerId, CancellationToken ct);
  Task<AccountEntity?> FindAccount(string? accountNo, CancellationToken ct);
  Task<List<AccountEntity>?> FetchRelatedAccount(Guid customerId, CancellationToken ct);
  Task<List<AccountEntity>?> FetchAccounts(CancellationToken ct);
  Task Update(AccountEntity update, CancellationToken ct);
}
