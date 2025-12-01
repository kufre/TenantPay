using Microsoft.AspNetCore.Mvc;
using Shared.Common;

namespace AccountService.Application;

[ApiController]
[Route("api/v1/Accounts/Health")]
[ApiExplorerSettings(GroupName = "Account")]
[Produces("application/json")]
public class HealthCheckController() : ControllerBase
{
  [HttpGet]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ApiResponse<>), StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> Health()
  {
    return Ok(ApiResponse<object>.Ok("Ok"));
  }
}
