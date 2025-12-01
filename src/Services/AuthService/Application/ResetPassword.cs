
using AuthService.Application.Dto;
using AuthService.Application.Interfaces;
using AuthService.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shared.Common;
using static AuthService.Application.ResetPassword;

namespace AuthService.Application;

[ApiController]
[Route("api/v1/Auth/ResetPassword")]
[ApiExplorerSettings(GroupName = "Authentication")]
[Produces("application/json")]
public class ResetPasswordController(IMediator mediator) : ControllerBase
{
  [HttpPost]
  [ProducesResponseType(typeof(ApiResponse<UserLoginResponse>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
  {
    var command = new ResetPasswordCommand(request);
    var result = await mediator.Send(command);
    return Ok(result);
  }
}
public static class ResetPassword
{
  public record ResetPasswordCommand(ResetPasswordRequest Command) : IRequest<Result<string>>;

  internal sealed class Handler(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ITokenService tokenService, ILogger<Handler> logger) : IRequestHandler<ResetPasswordCommand, Result<string>>
  {
    public async Task<Result<string>> Handle(ResetPasswordCommand request, CancellationToken ct)
    {
      try
      {
        var cmd = request.Command;
        var user = await userManager.FindByEmailAsync(cmd.Email);
        if (user is null)
          return Result<string>.Failure("Invalid activation request.");

        if (user.ResetPasswordCode != cmd.Code || user.ResetPasswordExpiry < DateTime.UtcNow)
          return Result<string>.Failure("Invalid activation request.");

        var removePasswordResult = await userManager.RemovePasswordAsync(user);
        if (!removePasswordResult.Succeeded)
          return Result<string>.Failure(removePasswordResult.Errors.Select(e => e.Description).FirstOrDefault());

        var addPasswordResult = await userManager.AddPasswordAsync(user, cmd.NewPassword);
        if (!addPasswordResult.Succeeded)
          return Result<string>.Failure(addPasswordResult.Errors.Select(e => e.Description).FirstOrDefault());

        // clear reset info
        user.ResetPasswordCode = null;
        user.ResetPasswordExpiry = null;
        await userManager.UpdateAsync(user);

        // invalidate existing tokens
        await userManager.UpdateSecurityStampAsync(user);

        var activationCode = new Random().Next(100000, 999999).ToString(); // 6 digits
        user.ActivationCode = activationCode;
        //user.ActivationExpiry = DateTime.UtcNow.AddMinutes(15)
        await userManager.UpdateAsync(user);
        // publish event
        return Result<string>.Success("Account activated successfully.");
      }
      catch (Exception ex)
      {
        var message = ex.InnerException?.Message ?? ex.Message;
        logger.LogError(ex, message);
        return Result<string>.Failure(message);
        // reaise error event
      }
    }
  }

}
