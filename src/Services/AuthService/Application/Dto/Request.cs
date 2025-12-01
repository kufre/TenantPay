

namespace AuthService.Application.Dto;

public record UserLoginRequest(string Email, string Password);
public record ChangePasswordRequest(string Email, string NewPassword, string CurrentPassword);
public record ResetPasswordRequest(string Email, string Code, string NewPassword);
public record ForgotPasswordRequest(string Email);
public record ActivateAccount(string Email, string ActivationCode);
public record CreateUserRequest(string Email, string ActivationCode);
