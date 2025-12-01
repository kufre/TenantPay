

namespace Shared.Events.AccountService;

public class CreateCustomerAccountEvent
{
  public Guid? CustomerId { get; set; }
  public string? AccountNumber { get; set; }
  public string? AccountName { get; set; }
  public string? AccountType { get; set; }
  public decimal? Balance { get; set; }
  public string? Currency { get; set; }
  public string? Status { get; set; }
  public bool IsActive { get; set; }
}
