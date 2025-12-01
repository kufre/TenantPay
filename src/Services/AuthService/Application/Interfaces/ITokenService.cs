
using AuthService.Infrastructure.Persistence;

namespace AuthService.Application.Interfaces;

public interface ITokenService
{
  Task<string> GenerateTokenAsync(ApplicationUser user, Guid tenantId, List<string> role);
  Task<string> GenerateRefreshTokenAsync(ApplicationUser user);
}
