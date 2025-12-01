
using TransactionService.Application.Interfaces;
using TransactionService.Infrastructure.Persistence;

namespace TransactionService.Infrastructure.Repositories;

public class UnitOfWork(
    ApplicationDbContext context,
    ITransactionRepository transactionRepository
) : IUnitOfWork
{
  public ITransactionRepository TransactionRepository => transactionRepository ?? new TransactionRepository(context);
  public Task<int> SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
  public void Dispose() => context.Dispose();
}
