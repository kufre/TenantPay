
using TransactionService.Application.Interfaces;
using TransactionService.Domain.Entities;
using TransactionService.Infrastructure.Persistence;

namespace TransactionService.Infrastructure.Repositories;

public class LedgerRepository(ApplicationDbContext context) : ILedgerRepository
{
  public Task<LedgerEntity> AddAsync(LedgerEntity ledger, CancellationToken ct = default)
  {
    throw new NotImplementedException();
  }

  public Task<bool> AddRangeAsync(IEnumerable<LedgerEntity> ledgers, CancellationToken ct = default)
  {
    throw new NotImplementedException();
  }
}
