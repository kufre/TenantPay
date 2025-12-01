

namespace Shared.Events.AuthService;

public class CreateCustomerUserEvent
{
  public Guid CustomerId { get; set; }
  public string? FirstName { get; set; }
  public string? LastName { get; set; }
  public string? Email { get; set; }
  public string? PhoneNo { get; set; }
}
