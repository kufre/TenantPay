
using TransactionService.Domain.Entities;

namespace TransactionService.Application.Interfaces;

public interface ITransactionRepository
{
  Task AddAsync(TransactionEntity transaction, CancellationToken ct = default);
  Task<TransactionEntity> UpdateAsync(TransactionEntity transaction, CancellationToken ct = default);
  Task<List<TransactionEntity>> FetchTransactionHistories(Guid customerId, CancellationToken ct = default);
  Task<TransactionEntity> FetchTransactionHistory(Guid id, Guid customerId, CancellationToken ct = default);
}
