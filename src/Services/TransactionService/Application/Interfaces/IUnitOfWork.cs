

namespace TransactionService.Application.Interfaces;

public interface IUnitOfWork
{
  ITransactionRepository TransactionRepository { get; }
  Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
