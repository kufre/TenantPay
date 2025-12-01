
using TransactionService.Domain.Entities;

namespace TransactionService.Application.Interfaces;

public interface ILedgerRepository
{
  Task<LedgerEntity> AddAsync(LedgerEntity ledger, CancellationToken ct = default);
  Task<bool> AddRangeAsync(IEnumerable<LedgerEntity> ledgers, CancellationToken ct = default);

}
