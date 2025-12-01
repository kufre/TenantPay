
using AccountService.Application.Interfaces;
using AccountService.Domain.Entities;
using AccountService.Infrastructure.Mappers;
using AccountService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AccountService.Infrastructure.Repositories;

public class AccountRepository(ApplicationDbContext context) : IAccountRepository
{
  public async Task CreateCustomerAccount(AccountEntity account, CancellationToken ct = default)
  {
    var newAccount = account.ToEntity();
    await context.Accounts.AddAsync(newAccount, ct);
    await context.SaveChangesAsync(ct);
  }

  public async Task<List<AccountEntity>?> FetchAccounts(CancellationToken ct)
  {
    var accounts = await context.Accounts
       .AsNoTracking().ToListAsync(ct);

    if (accounts == null || accounts.Count == 0)
      return null;

    return accounts.ToEntityList();
  }

  public async Task<List<AccountEntity>?> FetchRelatedAccount(Guid customerId, CancellationToken ct)
  {
    var accounts = await context.Accounts
        .AsNoTracking()
        .Where(a => a.CustomerId == customerId)
        .ToListAsync(ct);

    if (accounts == null || accounts.Count == 0)
      return null;

    return accounts.ToEntityList();
  }

  public async Task<AccountEntity?> FindAccount(string? accountNo, CancellationToken ct)
  {
    var accounts = await context.Accounts.FirstOrDefaultAsync(ctx => ctx.AccountNumber!.Equals(accountNo), ct);
    return accounts?.ToDomain();
  }

  public async Task Update(AccountEntity update, CancellationToken ct)
  {
    var existingAccount = await context.Accounts.FirstOrDefaultAsync(a => a.Id == update.Id, ct);

    if (existingAccount == null)
      throw new InvalidOperationException("Account not found");
    context.Entry(existingAccount).CurrentValues.SetValues(update);

    await context.SaveChangesAsync(ct);
  }

  public async Task<AccountEntity?> ValidateCustomerAccount(string? accountNo, Guid CustomerId, CancellationToken ct)
  {
    var account = await context.Accounts.FirstOrDefaultAsync(ctx => ctx.AccountNumber!.Equals(accountNo) && ctx.CustomerId == CustomerId, ct);
    return account?.ToDomain() ?? null;
  }
}
