
using CustomerService.Infrastructure.Persistence;
using Shared.Common;

namespace CustomerService.Domain.Entities;

public class CustomerEntity : AggregateRoot<Guid>
{
  public string? CustomerType { get; private set; }
  public string? BusinessName { get; private set; }
  public string? PhoneNo { get; private set; }
  public string? Email { get; private set; }
  public string? Address { get; private set; }
  public bool IsActive { get; private set; }
  public CustomerKycEntity? Kyc { get; private set; }

  private CustomerEntity() { }

  private CustomerEntity(string? cutomerType, string? businessName, string email, string phoneNo, string address)
      : base(Guid.NewGuid())
  {
    CustomerType = cutomerType;
    BusinessName = businessName;
    Email = email;
    PhoneNo = phoneNo;
    Address = address;
    // AddDomainEvent(new UserCreatedEvent(Id, Name, email, ActivationCode ?? ""));
  }

  public static CustomerEntity Rehydrate(Guid id, string? cutomerType, string? businessName, string? email, string? phoneNo, string? address)
  {
    var entity = new CustomerEntity
    {
      Id = id,
      CustomerType = cutomerType,
      BusinessName = businessName,
      Email = email,
      PhoneNo = phoneNo,
      Address = address,
    };
    return entity;
  }

  public static Result<CustomerEntity> Create(string? cutomerType, string? businessName, string email, string phoneNo, string address)
  {
    if (string.IsNullOrWhiteSpace(cutomerType))
      return Result<CustomerEntity>.Failure("first name cannot be empty.");

    if (string.IsNullOrWhiteSpace(businessName))
      return Result<CustomerEntity>.Failure("last name cannot be empty.");

    if (string.IsNullOrWhiteSpace(email))
      return Result<CustomerEntity>.Failure("email cannot be empty.");

    return Result<CustomerEntity>.Success(new CustomerEntity(cutomerType, businessName, email, phoneNo, address));
  }
  public void SetKyc(CustomerKycEntity? kycEntity)
  {
    if (kycEntity is null)
      throw new ArgumentNullException(nameof(kycEntity));

    if (Kyc is not null)
      throw new InvalidOperationException("Customer already has a KYC record.");

    Kyc = kycEntity;
    UpdatedAt = DateTime.UtcNow;
  }

  public void Activate() => IsActive = true;
  public void Deactivate() => IsActive = false;
}
