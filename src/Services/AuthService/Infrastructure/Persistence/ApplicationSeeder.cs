
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Persistence;

public static class ApplicationSeeder
{
  public static async Task SeedIdentityAsync(this IHost host)
  {
    using var scope = host.Services.CreateScope();
    var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
    string[] roles = ["Maker", "Authorizer", "Super Maker", "Super Authorizer"];
    foreach (var r in roles)
    {
      if (!await roleMgr.RoleExistsAsync(r))
      {
        await roleMgr.CreateAsync(new ApplicationRole
        {
          Id = Guid.NewGuid(),
          Name = r,
          NormalizedName = r.ToUpper()
        });
      }
    }

    var roleClaims = new Dictionary<string, string[]>
    {
      { "Maker", new[] { "Transaction.View", "Transaction.Initiate"} },
      { "Authorizer", new[] { "Transaction.View", "Transaction.Approve"} },
      { "Super Maker", new[] { "Customer.View", "Customer.Manage"} },
      { "Super Authorizer", new[] { "Customer.View", "Audit.View"} },
    };

    foreach (var kvp in roleClaims)
    {
      var role = await roleMgr.FindByNameAsync(kvp.Key);
      var claims = await roleMgr.GetClaimsAsync(role!);

      foreach (var claimName in kvp.Value)
      {
        if (!claims.Any(c => c.Type == claimName))
        {
          await roleMgr.AddClaimAsync(role!, new System.Security.Claims.Claim("Permission", claimName));
        }
      }
    }
  }

  public static async Task RunMigration(this IHost host)
  {
    using var scope = host.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await context.Database.EnsureCreatedAsync();
    await context.Database.MigrateAsync();
  }
}
