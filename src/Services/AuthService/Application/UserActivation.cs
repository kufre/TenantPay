
using AuthService.Application.Dto;
using AuthService.Application.Interfaces;
using AuthService.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shared.Common;
using Shared.Enums;
using static AuthService.Application.UserActivation;

namespace AuthService.Application;

[ApiController]
[Route("api/v1/Auth/Activation")]
[ApiExplorerSettings(GroupName = "Authentication")]
[Produces("application/json")]
public class UserActivationController(IMediator mediator) : ControllerBase
{
  [HttpPost]
  [ProducesResponseType(typeof(ApiResponse<UserLoginResponse>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> Activation([FromBody] ActivateAccount request)
  {
    var command = new UserActivationCommand(request);
    var result = await mediator.Send(command);
    if (!result.IsSuccess) return BadRequest(ApiResponse<object>.BadRequest(result.Error!));
    return Ok(ApiResponse<object>.Ok(result.Value));
  }
}
public static class UserActivation
{
  public record UserActivationCommand(ActivateAccount Command) : IRequest<Result<string>>;

  internal sealed class Handler(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ITokenService tokenService, ILogger<Handler> logger) : IRequestHandler<UserActivationCommand, Result<string>>
  {
    public async Task<Result<string>> Handle(UserActivationCommand request, CancellationToken ct)
    {
      try
      {
        var cmd = request.Command;
        var user = await userManager.FindByEmailAsync(cmd.Email);
        if (user is null)
          return Result<string>.Failure("Invalid activation request.");

        if (user.Status != (int)UserStatus.Pending)
          return Result<string>.Failure("Account already activated.");

        if (user.ActivationCode != cmd.ActivationCode || user.ActivationCodeExpiry < DateTime.UtcNow)
          return Result<string>.Failure("Incorrect or expired activation code.");

        user.Status = (int)UserStatus.Active;
        user.ActivationCode = null;
        // user.ActivationExpiry = null;

        await userManager.UpdateAsync(user);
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
