
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CustomerService.Infrastructure.Persistence;

public class CustomerKyc
{
  [Key]
  public Guid Id { get; set; }
  [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
  public long Sn { get; set; }
  public Guid? CustomerId { get; set; }
  public string? FirstName { get; set; }
  public string? LastName { get; set; }
  public string? PhoneNo { get; set; }
  public string? Email { get; set; }
  public string? Address { get; set; }
  public string? IDType { get; set; }
  public string? IDNumber { get; set; }
  public string? Country { get; set; }
  public string? KycLevel { get; set; }
  public string? VerificationStatus { get; set; }
  public string? RejectionReason { get; set; }
  public DateTime CreatedAt { get; set; }
  public DateTime UpdatedAt { get; set; }
  public virtual Customer? Customer { get; set; }
}
