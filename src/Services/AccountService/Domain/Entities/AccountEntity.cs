
using System.Security.Cryptography;
using Shared.Common;
using Shared.ValueObject;

namespace AccountService.Domain.Entities;


public enum AccountStatus
{
  Active,
  Frozen,
  Closed
}
public class AccountEntity : Entity<Guid>
{
  public string? AccountNumber { get; private set; }
  public string? AccountName { get; private set; }
  public string? Currency { get; private set; }
  public string? AccountType { get; private set; }
  public Guid CustomerId { get; private set; }
  public Money? Balance { get; private set; }
  public string? Status { get; private set; }
  public string? CorrelationId { get; set; }

  protected AccountEntity() { } // EF Core

  private AccountEntity(string? accountName, Guid? customerId, Money initialBalance, string? accountStatus, string? currency) : base(Guid.NewGuid())
  {
    AccountNumber = GenerateAccountNo();
    AccountName = accountName;
    CustomerId = customerId!.Value;
    Balance = initialBalance;
    Status = accountStatus!;
    Currency = currency;

  }

  public static Result<AccountEntity> Create(string? accountName, Guid? customerId, string? accountStatus, string currency = "NGN")
  {
    if (string.IsNullOrWhiteSpace(accountName))
      return Result<AccountEntity>.Failure("Account number is required");

    if (string.IsNullOrWhiteSpace(accountName))
      return Result<AccountEntity>.Failure("Account Name is required");

    if (string.IsNullOrEmpty(customerId.ToString()))
      return Result<AccountEntity>.Failure("Invalid customer ID");

    var initialBalance = Money.Zero(currency!).Value;

    var account = new AccountEntity(accountName, customerId, initialBalance, accountStatus, currency);

    return Result<AccountEntity>.Success(account);
  }
  public static AccountEntity Rehydrate(Guid id, Guid? customerId, string? accountNo, string? accountName, string? currency, Money? balance, string? status)
  {
    var entity = new AccountEntity
    {
      Id = id,
      CustomerId = customerId.Value,
      AccountNumber = accountNo,
      AccountName = accountName,
      Currency = currency,
      Status = status,
      Balance = balance!,
    };
    return entity;
  }

  public Result<AccountEntity> Credit(Money amount)
  {
    if (Status != nameof(AccountStatus.Active))
      return Result<AccountEntity>.Failure("Account is not active");

    Balance = Balance?.Add(amount).Value;
    UpdatedAt = DateTime.UtcNow;
    return Result<AccountEntity>.Success(this);
  }

  public Result<AccountEntity> Debit(Money amount)
  {
    if (Status != nameof(AccountStatus.Active))
      return Result<AccountEntity>.Failure("Account is not active");

    if (Balance?.Amount < amount.Amount)
      return Result<AccountEntity>.Failure("Insufficient funds");

    Balance = Balance?.Subtract(amount).Value;
    UpdatedAt = DateTime.UtcNow;
    return Result<AccountEntity>.Success(this);
  }

  public Result<AccountEntity> Freeze()
  {
    if (Status == nameof(AccountStatus.Closed))
      return Result<AccountEntity>.Failure("Cannot freeze a closed account");

    Status = nameof(AccountStatus.Frozen);
    UpdatedAt = DateTime.UtcNow;
    return Result<AccountEntity>.Success(this);
  }

  public Result<AccountEntity> Unfreeze()
  {
    if (Status != nameof(AccountStatus.Frozen))
      return Result<AccountEntity>.Failure("Account is not frozen");

    Status = nameof(AccountStatus.Frozen);
    UpdatedAt = DateTime.UtcNow;
    return Result<AccountEntity>.Success(this);
  }

  public Result<AccountEntity> Close()
  {
    if (Balance?.Amount != 0)
      return Result<AccountEntity>.Failure("Cannot close account with non-zero balance");

    Status = nameof(AccountStatus.Closed);
    UpdatedAt = DateTime.UtcNow;
    return Result<AccountEntity>.Success(this);
  }

  public string GenerateAccountNo()
  {
    byte[] bytes = new byte[8]; // 64-bit
    RandomNumberGenerator.Fill(bytes);
    long number = BitConverter.ToInt64(bytes, 0);
    number = Math.Abs(number % 9_000_000_000L) + 1_000_000_000L; // ensures 10 digits
    return number.ToString();
  }
}

