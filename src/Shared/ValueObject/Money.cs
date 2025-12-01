
using Shared.Common;

namespace Shared.ValueObject;

public sealed class Money : IEquatable<Money>
{
  public decimal Amount { get; }
  public string Currency { get; }

  private Money(decimal amount, string currency)
  {
    Amount = amount;
    Currency = currency.ToUpper();
  }

  public static Result<Money> Create(decimal? amount, string currency)
  {
    if (string.IsNullOrWhiteSpace(currency))
      return Result<Money>.Failure("Currency is required");

    if (amount < 0)
      return Result<Money>.Failure("Amount cannot be negative");

    return Result<Money>.Success(new Money(amount!.Value, currency));
  }

  public static Result<Money> Zero(string currency)
  {
    return Create(0, currency);
  }

  public Result<Money> Add(Money other)
  {
    if (Currency != other.Currency)
      return Result<Money>.Failure("Cannot operate on different currencies");

    return Result<Money>.Success(new Money(Amount + other.Amount, Currency));
  }

  public Result<Money> Subtract(Money other)
  {
    if (Currency != other.Currency)
      return Result<Money>.Failure("Cannot operate on different currencies");

    if (Amount < other.Amount)
      return Result<Money>.Failure("Insufficient funds");

    return Result<Money>.Success(new Money(Amount - other.Amount, Currency));
  }

  public Result<Money> Multiply(decimal factor)
  {
    if (factor <= 0)
      return Result<Money>.Failure("Factor must be greater than zero");

    return Result<Money>.Success(new Money(Amount * factor, Currency));
  }

  // Equality (value semantics)
  public bool Equals(Money? other)
  {
    if (other is null) return false;
    return Amount == other.Amount && Currency == other.Currency;
  }

  public override bool Equals(object? obj) => Equals(obj as Money);
  public override int GetHashCode() => HashCode.Combine(Amount, Currency);

  public override string ToString() => $"{Currency} {Amount:N2}";
}
