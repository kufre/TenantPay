using System;


using Shared.ValueObject;

namespace Shared.Events.TransactionService;

public class InitiatedTransactionEvent
{
  public Guid CustomerId { get; set; }
  public Guid? AccountId { get; set; }
  public Guid? DestinationAccountId { get; set; }
  public string? Reference { get; set; }
  public string? AccountNo { get; set; }
  public string? AccountName { get; set; }
  public string? DestinationAccountNo { get; set; }
  public string? DestinationAccountName { get; set; }
  public decimal? Amount { get; set; }
  public string? Currency { get; set; }
  public string? TransactionType { get; set; }
  public string? Narration { get; set; }
  public string? CorrelationId { get; set; }
}
