

namespace TransactionService.Infrastructure.Persistence;

public class Ledger
{
  public Guid Id { get; set; }
  public long Sn { get; set; }
  public Guid TransactionId { get; set; }
  public Guid AccountId { get; set; }
  public string? CorrelationId { get; set; }
  public string? AccountNo { get; set; }
  public string? AccountNmae { get; set; }
  public string? EntryType { get; set; }
  public decimal? Amount { get; set; }
  public DateTime CreatedAt { get; set; }
  public virtual Transaction? Transaction { get; set; }
}
