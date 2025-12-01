
using Shared.ValueObject;
using TransactionService.Domain.Entities;
using TransactionService.Infrastructure.Persistence;

namespace TransactionService.Infrastructure.Mapper;

public static class TransactionMapper
{
  public static Transaction ToEntity(this TransactionEntity entity)
  {
    var domain = new Transaction
    {
      Id = entity.Id,
      CustomerId = entity.CustomerId,
      AccountId = entity.AccountId,
      Reference = entity.Reference,
      AccountNo = entity.AccountNo,
      AccountName = entity.AccountName,
      TransactionType = entity.TransactionType,
      Amount = entity.Amount!.Amount,
      Currency = entity.Amount.Currency,
      CreatedAt = entity.CreatedAt,
      Ledgers = entity.Ledgers?.Select(x => x.ToEntity()).ToList() ?? []
    };

    return domain;
  }

  public static TransactionEntity ToDomain(this Transaction entity)
  {
    var money = Money.Create(entity.Amount, entity.Currency!);

    LedgerEntity? sourceLedger = null;
    LedgerEntity? destinationLedger = null;

    var ledgerEntities = entity.Ledgers?
        .Select(l =>
        {
          var ledger = LedgerEntity.Rehydrate(
              l.Id,
              l.AccountNo,
              l.AccountNmae,
              l.EntryType,
              l.Amount,
              l.CorrelationId);

          if (ledger.Type == nameof(EntryType.Debit))
            sourceLedger = ledger;
          else if (ledger.Type == nameof(EntryType.Credit))
            destinationLedger = ledger;

          return ledger;
        })
        .ToList();

    return TransactionEntity.Rehydrate(
        entity.Id,
        entity.CustomerId,
        entity.AccountNo,
        entity.AccountName,
        money.Value,
        entity.CorrelationId,
        entity.Narration,
        entity.Reference,
        entity.TransactionType,
        destinationLedger?.AccountNo,      // Beneficiary Account Number
        destinationLedger?.AccountName,    // Beneficiary Account Name
        entity.TransactionStatus,
        ledgerEntities
    );
  }

}
