
using Microsoft.AspNetCore.Identity;

namespace TransactionService.Infrastructure.Persistence;

public class Transaction
{
  public Guid Id { get; set; }
  public long Sn { get; set; }
  public Guid CustomerId { get; set; }
  public Guid? AccountId { get; set; }
  public string? Reference { get; set; }
  public string? AccountNo { get; set; }
  public string? AccountName { get; set; }
  public decimal? Amount { get; set; }
  public string? Currency { get; set; }
  public string? TransactionType { get; set; }
  public string? Narration { get; set; }
  public string? TransactionStatus { get; set; }
  public string? CorrelationId { get; set; }
  public DateTime? CreatedAt { get; set; }
  public virtual ICollection<Ledger>? Ledgers { get; set; }

}
