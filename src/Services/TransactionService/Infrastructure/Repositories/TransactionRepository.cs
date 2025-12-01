
using Microsoft.EntityFrameworkCore;
using TransactionService.Application.Interfaces;
using TransactionService.Domain.Entities;
using TransactionService.Infrastructure.Mapper;
using TransactionService.Infrastructure.Persistence;

namespace TransactionService.Infrastructure.Repositories;

public class TransactionRepository(ApplicationDbContext context) : ITransactionRepository
{
  public async Task AddAsync(TransactionEntity transaction, CancellationToken ct = default)
  {
    var createtransaction = transaction.ToEntity();
    await context.Transactions.AddAsync(createtransaction, ct);
  }

  public Task<TransactionEntity> UpdateAsync(TransactionEntity transaction, CancellationToken ct = default)
  {
    throw new NotImplementedException();
  }

  public async Task<List<TransactionEntity>> FetchTransactionHistories(Guid customerId, CancellationToken ct = default)
  {
    var transaction = await context.Transactions.Include(ctx => ctx.Ledgers).Where(ctx => ctx.CustomerId == customerId).ToListAsync(ct);
    var response = transaction.Select(entity => entity.ToDomain()).ToList();
    return response;
  }

  public async Task<TransactionEntity> FetchTransactionHistory(Guid id, Guid customerId, CancellationToken ct = default)
  {
    var transaction = await context.Transactions.Include(ctx => ctx.Ledgers).Where(ctx => ctx.Id == id && ctx.CustomerId == customerId).FirstOrDefaultAsync(ct);
    return transaction.ToDomain();
  }
}
