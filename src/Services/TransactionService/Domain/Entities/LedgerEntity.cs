using Shared.Common;
using Shared.ValueObject;

namespace TransactionService.Domain.Entities;

public enum EntryType
{
  Debit,
  Credit
}

public class LedgerEntity : Entity<Guid>
{
  public Guid CustomerId { get; private set; }
  public Guid? AccountId { get; private set; }
  public Guid TransactionId { get; private set; }
  public string? AccountNo { get; private set; }
  public string? AccountName { get; private set; }
  public string? Type { get; private set; }
  public decimal? Amount { get; private set; }
  public string? CorrelationId { get; private set; }
  public string? Description { get; private set; }

  protected LedgerEntity() { } // EF Core

  private LedgerEntity(Guid customerId, Guid transactionId, Guid? accountId, string? accountNo,
  string? accountName, string type, decimal? amount, string? correlationId, string? description = null) : base(Guid.NewGuid())
  {
    TransactionId = transactionId;
    CustomerId = customerId;
    AccountId = accountId;
    AccountNo = accountNo;
    AccountName = accountName;
    Type = type;
    Amount = amount;
    CorrelationId = correlationId;
    Description = description;
  }

  public static Result<LedgerEntity> Create(Guid customerId, Guid transactionId, Guid? accountId, string? accountNo, string? accountName, string type, decimal? amount, string? correlationId, string? description)
  {

    if (amount == null)
      return Result<LedgerEntity>.Failure("Amount is required");

    if (string.IsNullOrWhiteSpace(correlationId))
      return Result<LedgerEntity>.Failure("CorrelationId is required");

    return Result<LedgerEntity>.Success(new LedgerEntity(customerId, transactionId, accountId, accountNo, accountName, type, amount, correlationId, description));
  }

  public Result<LedgerEntity> UpdateDescription(string description)
  {
    if (string.IsNullOrWhiteSpace(description))
      return Result<LedgerEntity>.Failure("Description cannot be empty");

    Description = description;
    UpdatedAt = DateTime.UtcNow;
    return Result<LedgerEntity>.Success(this);
  }

  public static LedgerEntity Rehydrate(Guid id, string? accountNo, string? accountName, string? type, decimal? amount, string? correlationId)
  {
    var entity = new LedgerEntity
    {
      Id = id,
      AccountNo = accountNo,
      AccountName = accountName,
      Type = type,
      Amount = amount,
      CorrelationId = correlationId,
    };
    return entity;
  }
}
