
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace CustomerService.Infrastructure.Persistence;

public class Customer
{
  [Key]
  public Guid Id { get; set; }
  [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
  public long Sn { get; set; }
  public string? CustomerType { get; set; }
  public string? BusinessName { get; set; }
  public string? PhoneNo { get; set; }
  public string? Email { get; set; }
  public string? Address { get; set; }
  public bool IsActive { get; set; }
  public DateTime CreatedAt { get; set; }
  public DateTime UpdatedAt { get; set; }
}
