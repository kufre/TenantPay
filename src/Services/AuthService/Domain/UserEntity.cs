
using Shared.Common;

namespace AuthService.Domain;

public class UserEntity : Entity<Guid>
{
  public Guid CustomerId { get; private set; }
  public string? FirstName { get; private set; }
  public string? LastName { get; private set; }
  public string? Email { get; private set; }
  public string AvatarUrl { get; private set; }
  public string ActivationCode { get; private set; }
  public string ResetPasswordCode { get; private set; }
  public string DefautPassword { get; private set; }
  public DateTime ResetPasswordExpiry { get; private set; }
  public DateTime ActivationCodeExpiry { get; private set; }

  protected UserEntity() { } // EF Core

  protected UserEntity(
      Guid customerId,
      string firstName,
      string lastName,
      string email,
      string avatarUrl,
      string defaultPassword,
      string activationCode) : base(Guid.NewGuid())
  {
    CustomerId = customerId;
    FirstName = firstName;
    LastName = lastName;
    Email = email;
    AvatarUrl = avatarUrl;
    DefautPassword = defaultPassword;
    ActivationCode = activationCode;
    ActivationCodeExpiry = DateTime.UtcNow.AddMinutes(5);
    ResetPasswordCode = string.Empty;
    ResetPasswordExpiry = DateTime.UtcNow;
  }

  public static Result<UserEntity> Create(Guid customerId, string firstName, string lastName, string email)
  {
    if (string.IsNullOrWhiteSpace(firstName))
      return Result<UserEntity>.Failure("First name is required");

    if (string.IsNullOrWhiteSpace(lastName))
      return Result<UserEntity>.Failure("Last name is required");

    var user = new UserEntity(customerId, firstName, lastName, email, "", GenerateDefaultPassword(), GenerateActivationCode());
    return Result<UserEntity>.Success(user);
  }

  public Result<string> UpdateFullName(string firstName, string lastName)
  {
    if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
      return Result<string>.Failure("First name and Last name are required");

    FirstName = firstName;
    LastName = lastName;
    return Result<string>.Success("Name updated.");
  }

  public Result<string> UpdateAvatar(string url)
  {
    if (string.IsNullOrWhiteSpace(url))
      return Result<string>.Failure("Invalid avatar URL");

    AvatarUrl = url;
    return Result<string>.Success("Avatar updated.");
  }

  public Result<string> SetActivationCode(string code, DateTime expiry)
  {
    if (string.IsNullOrWhiteSpace(code))
      return Result<string>.Failure("Invalid activation code");

    ActivationCode = code;
    ActivationCodeExpiry = expiry;
    return Result<string>.Success("Activation code set.");
  }

  public Result<string> SetResetPasswordCode(string code, DateTime expiry)
  {
    if (string.IsNullOrWhiteSpace(code))
      return Result<string>.Failure("Invalid reset password code");

    ResetPasswordCode = code;
    ResetPasswordExpiry = expiry;
    return Result<string>.Success("Reset password code set.");
  }

  private static string GenerateDefaultPassword()
  {
    // Example: randomly generate an 8-character password
    const string chars = "#$%&#ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123&^%456789";
    var random = new Random();
    return new string(Enumerable.Repeat(chars, 13)
        .Select(s => s[random.Next(s.Length)]).ToArray());
  }

  private static string GenerateActivationCode()
  {
    var random = new Random();
    return random.Next(100000, 999999).ToString(); // 6-digit numeric code
  }
}
