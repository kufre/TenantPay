using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shared.Events.NotificationService;

public class SendTransactionAlertCommand
{
  public Guid? CustomerId { get; set; }
  public string? Email { get; set; }
  public string? FullName { get; set; }
  public string? AccountNumber { get; set; }
  public decimal? Amount { get; set; }
  public decimal? Balance { get; set; }
  public string? Date { get; set; }
  public string Reference { get; set; }

}
