
using Shared.ValueObject;
using TransactionService.Domain.Entities;
using TransactionService.Infrastructure.Persistence;

namespace TransactionService.Infrastructure.Mapper;

public static class LedgerMapper
{
  public static Ledger ToEntity(this LedgerEntity entity)
  {
    return new Ledger
    {
      Id = entity.Id,
      TransactionId = entity.TransactionId,
      AccountId = entity.AccountId!.Value,
      EntryType = entity.Type,
      Amount = entity.Amount!,
      CorrelationId = entity.CorrelationId,
      AccountNo = entity.AccountNo,
      AccountNmae = entity.AccountName,
      CreatedAt = entity.CreatedAt
    };
  }

  public static LedgerEntity ToDomain(this Ledger entity)
  {

    return LedgerEntity.Rehydrate(entity.Id, entity.AccountNo, entity.AccountNmae, entity.EntryType, entity.Amount, entity.CorrelationId);
  }
}

