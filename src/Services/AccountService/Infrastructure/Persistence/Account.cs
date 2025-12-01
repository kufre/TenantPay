
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace AccountService.Infrastructure.Persistence;

public class Account
{
  [Key]
  public Guid Id { get; set; }
  [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
  public long Sn { get; set; }
  public Guid? CustomerId { get; set; }
  public string? AccountNumber { get; set; }
  public string? AccountName { get; set; }
  public string? AccountType { get; set; }
  public decimal? Balance { get; set; }
  public string? Currency { get; set; }
  public string? Status { get; set; }
  public bool IsActive { get; set; }
  public DateTime CreatedAt { get; set; }
  public DateTime UpdatedAt { get; set; }
}
