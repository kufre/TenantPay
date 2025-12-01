
using Shared.Common;

namespace CustomerService.Domain.Entities;

public class CustomerKycEntity : Entity<Guid>
{
  public Guid CustomerId { get; private set; }  // Required
  public string FirstName { get; private set; } = string.Empty;
  public string LastName { get; private set; } = string.Empty;
  public string PhoneNo { get; private set; } = string.Empty;
  public string Email { get; private set; } = string.Empty;
  public string Address { get; private set; } = string.Empty;
  public string IDType { get; private set; } = string.Empty;       // NIN, BVN, Passport, DriverLicense
  public string IDNumber { get; private set; } = string.Empty;
  public string Country { get; private set; } = string.Empty;


  public KycLevel KycLevel { get; private set; } = KycLevel.Level1;
  public VerificationStatus VerificationStatus { get; private set; } = VerificationStatus.Pending;

  public string? RejectionReason { get; private set; }
  public DateTime SubmittedAt { get; private set; }
  public DateTime? VerifiedAt { get; private set; }

  public CustomerEntity Customer { get; private set; } = default!;

  private CustomerKycEntity() { }

  private CustomerKycEntity(CustomerEntity customer, string firstName, string lastName, string idType, string idNumber, string country)
      : base(Guid.NewGuid())
  {
    CustomerId = customer.Id;
    FirstName = firstName;
    LastName = lastName;
    IDType = idType;
    IDNumber = idNumber;
    Country = country;
    CreatedAt = DateTime.UtcNow;
    SubmittedAt = DateTime.UtcNow;
  }

  public static Result<CustomerKycEntity> Create(CustomerEntity customer, string? firstName, string? lastName, string idType, string idNumber, string country)
  {
    if (string.IsNullOrWhiteSpace(firstName))
      return Result<CustomerKycEntity>.Failure("first name cannot be empty.");

    if (string.IsNullOrWhiteSpace(lastName))
      return Result<CustomerKycEntity>.Failure("last name cannot be empty.");

    if (string.IsNullOrWhiteSpace(idType))
      return Result<CustomerKycEntity>.Failure("email cannot be empty.");

    return Result<CustomerKycEntity>.Success(new CustomerKycEntity(customer, firstName, lastName, idType, idNumber, country));
  }

  public static CustomerKycEntity Rehydrate(Guid id, string? cutomerType, string? businessName, string? email, string? phoneNo, string? address)
  {
    var entity = new CustomerKycEntity
    {
      Id = id,
    };
    return entity;
  }

  public void Approve(KycLevel level)
  {
    VerificationStatus = VerificationStatus.Approved;
    KycLevel = level;
    VerifiedAt = DateTime.UtcNow;
    UpdatedAt = DateTime.UtcNow;
  }

  public void Reject(string reason)
  {
    VerificationStatus = VerificationStatus.Rejected;
    RejectionReason = reason;
    UpdatedAt = DateTime.UtcNow;
  }
}

public enum KycLevel
{
  Level1 = 1, // basic
  Level2 = 2,
  Level3 = 3
}

public enum VerificationStatus
{
  Pending = 0,
  Approved = 1,
  Rejected = 2,
}