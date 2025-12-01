
using Microsoft.AspNetCore.Identity;

namespace AuthService.Infrastructure.Persistence;

public class ApplicationUser : IdentityUser<Guid>
{
  public long Sn { get; set; }
  public Guid CustomerId { get; set; }
  public string? FirstName { get; set; }
  public string? LastName { get; set; }
  public string? AvatarUrl { get; set; }
  public string? ActivationCode { get; set; }
  public string? ResetPasswordCode { get; set; }
  public DateTime? ResetPasswordExpiry { get; set; }
  public DateTime? ActivationCodeExpiry { get; set; }
  public int Status { get; set; }
}
