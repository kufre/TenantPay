
using AuthService.Application.Dto;
using AuthService.Application.Interfaces;
using AuthService.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shared.Common;
using static AuthService.Application.UserLogin;

namespace AuthService.Application;


[ApiController]
[Route("api/v1/Auth/Login")]
[ApiExplorerSettings(GroupName = "Authentication")]
[Produces("application/json")]
public class AuthenticationController(IMediator mediator) : ControllerBase
{
  [HttpPost]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> Login([FromBody] UserLoginRequest request)
  {
    var command = new UserLoginnCommand(request);
    var result = await mediator.Send(command);
    return Ok(result);
  }
}
public static class UserLogin
{
  public record UserLoginnCommand(UserLoginRequest Command) : IRequest<Result<UserLoginResponse>>;

  internal sealed class Handler(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ITokenService tokenService, ILogger<Handler> logger) : IRequestHandler<UserLoginnCommand, Result<UserLoginResponse>>
  {
    public async Task<Result<UserLoginResponse>> Handle(UserLoginnCommand request, CancellationToken ct)
    {
      try
      {
        var cmd = request.Command;
        var user = await userManager.FindByEmailAsync(cmd.Email);
        if (user is null)
          return Result<UserLoginResponse>.Failure("invalid user name or password");

        var result = await signInManager.CheckPasswordSignInAsync(user, cmd.Password, false);
        if (!result.Succeeded)
          return Result<UserLoginResponse>.Failure("invalid user name or password");

        var roles = (await userManager.GetRolesAsync(user)).ToList();

        var token = await tokenService.GenerateTokenAsync(user, user.CustomerId, roles);

        var response = new UserLoginResponse($"{user.FirstName} {user.LastName}", user.Email, token, roles);

        return Result<UserLoginResponse>.Success(response);
      }
      catch (Exception ex)
      {
        var message = ex.InnerException?.Message ?? ex.Message;
        logger.LogError(ex, message);
        return Result<UserLoginResponse>.Failure(message);
        // reaise error event
      }
    }
  }

}
