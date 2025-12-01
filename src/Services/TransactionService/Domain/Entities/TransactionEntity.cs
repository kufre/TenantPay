
using Shared.Common;
using Shared.Enums;
using Shared.ValueObject;

namespace TransactionService.Domain.Entities;

public class TransactionEntity : AggregateRoot<Guid>
{
  public Guid CustomerId { get; private set; }
  public string? CorrelationId { get; set; }
  public Guid AccountId { get; private set; }
  public string? AccountNo { get; private set; }
  public string? AccountName { get; private set; }
  public string? BeneficiaryAccountNo { get; private set; }
  public string? BeneficiaryAccountName { get; private set; }
  public Money? Amount { get; private set; }
  public string? Status { get; private set; }
  public string? Narration { get; private set; }
  public string? Reference { get; private set; }
  public string? TransactionType { get; private set; }
  private readonly List<LedgerEntity> _ledgers = [];
  public IReadOnlyCollection<LedgerEntity> Ledgers => _ledgers.AsReadOnly();


  protected TransactionEntity() { } // EF Core

  private TransactionEntity(Guid customerId, Guid? accountId, string? accountNo, string? accountNumber, Money? amount, string?
  correlationId, string? narration, string? reference, string? transactionType, string? status) : base(Guid.NewGuid())
  {
    CustomerId = customerId;
    AccountId = accountId!.Value;
    AccountNo = accountNo;
    AccountName = accountNumber;
    Amount = amount;
    CorrelationId = correlationId;
    Narration = narration;
    Reference = reference;
    TransactionType = transactionType;
    Status = status;
  }

  public static Result<TransactionEntity> Create(Guid customerId, Guid? accountId, string? accountNo, string? accountName, Money? amount, string? correlationId, string? narration, string? reference, string? transactionType, string? status)
  {
    if (string.IsNullOrEmpty(accountNo)) return Result<TransactionEntity>.Failure("Invalid sender account");
    if (string.IsNullOrEmpty(accountNo)) return Result<TransactionEntity>.Failure("Invalid receiver account");
    if (amount == null) return Result<TransactionEntity>.Failure("Amount is required");
    if (string.IsNullOrWhiteSpace(correlationId)) return Result<TransactionEntity>.Failure("CorrelationId is required");

    var transaction = new TransactionEntity(customerId, accountId, accountNo, accountName, amount, correlationId, narration, reference, transactionType, status);
    return Result<TransactionEntity>.Success(transaction);
  }

  public void AddLedger(LedgerEntity ledger) => _ledgers.Add(ledger);


  public Result<TransactionEntity> MarkCompleted()
  {
    if (Status.Equals(nameof(TransStatus.Pending)))
      return Result<TransactionEntity>.Failure("Only pending transactions can be completed");

    Status = nameof(TransStatus.Completed);
    UpdatedAt = DateTime.UtcNow;
    return Result<TransactionEntity>.Success(this);
  }

  public Result<TransactionEntity> MarkFailed(string? reason = null)
  {
    if (Status.Equals(nameof(TransStatus.Pending)))
      return Result<TransactionEntity>.Failure("Only pending transactions can be failed");

    Status = nameof(TransStatus.Failed);
    UpdatedAt = DateTime.UtcNow;
    return Result<TransactionEntity>.Success(this);
  }
  public static TransactionEntity Rehydrate(Guid id, Guid customerId, string? accountNo, string? accountName, Money amount,
   string? correlationId, string? narration, string? reference, string? transactionType, string? status, string? beneficiaryAccountNo, string? beneficiaryAccountName, List<LedgerEntity>? ledgers = null)
  {
    var entity = new TransactionEntity
    {
      Id = id,
      CustomerId = customerId,
      AccountNo = accountNo,
      AccountName = accountName,
      BeneficiaryAccountNo = beneficiaryAccountNo,
      BeneficiaryAccountName = beneficiaryAccountName,
      Amount = amount,
      CorrelationId = correlationId,
      TransactionType = transactionType,
      Narration = narration,
      Reference = reference,
      Status = status,
    };
    if (ledgers != null && ledgers.Any())
    {
      entity._ledgers.AddRange(ledgers);
    }
    return entity;
  }
}
