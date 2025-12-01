
using AuthService.Application.Dto;
using AuthService.Application.Interfaces;
using AuthService.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shared.Common;
using static AuthService.Application.ForgotPassword;

namespace AuthService.Application;

[ApiController]
[Route("api/v1/Auth/ForgotPassword")]
[ApiExplorerSettings(GroupName = "Authentication")]
[Produces("application/json")]
public class ForgotPasswordController(IMediator mediator) : ControllerBase
{
  [HttpPost]
  [ProducesResponseType(typeof(ApiResponse<UserLoginResponse>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
  {
    var command = new ForgotPasswordCommand(request);
    var result = await mediator.Send(command);
    return Ok(result);
  }
}
public static class ForgotPassword
{
  public record ForgotPasswordCommand(ForgotPasswordRequest Command) : IRequest<Result<string>>;

  internal sealed class Handler(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ITokenService tokenService, ILogger<Handler> logger) : IRequestHandler<ForgotPasswordCommand, Result<string>>
  {
    public async Task<Result<string>> Handle(ForgotPasswordCommand request, CancellationToken ct)
    {
      try
      {
        var cmd = request.Command;
        var user = await userManager.FindByEmailAsync(cmd.Email);
        if (user is null)
          return Result<string>.Failure("Invalid activation request.");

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
