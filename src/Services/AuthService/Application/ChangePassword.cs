
using AuthService.Application.Dto;
using AuthService.Application.Interfaces;
using AuthService.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shared.Common;
using static AuthService.Application.ChangePassword;

namespace AuthService.Application;

[ApiController]
[Route("api/v1/Auth/ChangePassword")]
[ApiExplorerSettings(GroupName = "Authentication")]
[Produces("application/json")]
public class ChangePasswordController(IMediator mediator) : ControllerBase
{
  [HttpPost]
  [ProducesResponseType(typeof(ApiResponse<UserLoginResponse>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
  {
    var command = new ChangePasswordCommand(request);
    var result = await mediator.Send(command);
    return Ok(result);
  }
}
public static class ChangePassword
{
  public record ChangePasswordCommand(ChangePasswordRequest Command) : IRequest<Result<string>>;

  internal sealed class Handler(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ILogger<Handler> logger) : IRequestHandler<ChangePasswordCommand, Result<string>>
  {
    public async Task<Result<string>> Handle(ChangePasswordCommand request, CancellationToken ct)
    {
      try
      {
        var cmd = request.Command;
        var user = await userManager.FindByEmailAsync(cmd.Email);
        if (user is null)
          return Result<string>.Failure("invalid user name or password");

        var result = await signInManager.CheckPasswordSignInAsync(user, cmd.CurrentPassword, false);
        if (!result.Succeeded)
          return Result<string>.Failure("Current password is incorrect.");

        var changePassowrd = await userManager.ChangePasswordAsync(user, cmd.CurrentPassword, cmd.NewPassword);
        if (!changePassowrd.Succeeded)
          return Result<string>.Failure(changePassowrd.Errors.Select(e => e.Description).FirstOrDefault());

        await userManager.UpdateSecurityStampAsync(user);
        return Result<string>.Success("Password changed successfully.");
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
