
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>(options)
{
  protected override void OnModelCreating(ModelBuilder builder)
  {
    base.OnModelCreating(builder);
    builder.Entity<Tenant>().ToTable("Tenants");
    builder.Entity<ApplicationUser>(entity =>
    {
      entity.Property(u => u.Sn)
                .ValueGeneratedOnAdd()
                .HasColumnType("bigint");
      entity.Property(u => u.FirstName)
                .HasMaxLength(100)
                .HasColumnType("varchar(100)")
                .IsRequired();
      entity.Property(u => u.LastName)
                .HasMaxLength(100)
                .HasColumnType("varchar(100)")
                .IsRequired();
      entity.Property(u => u.AvatarUrl)
                .HasMaxLength(250)
                .HasColumnType("varchar(250)");

      entity.Property(u => u.ActivationCode)
               .HasMaxLength(100)
               .HasColumnType("varchar(20)");
      entity.Property(u => u.Status)
                .HasColumnType("int");
    });
    builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
    builder.Entity<ApplicationUser>().ToTable("Users");
    builder.Entity<ApplicationRole>().ToTable("Roles");
    builder.Entity<IdentityUserClaim<Guid>>().ToTable("UsersClaims");
    builder.Entity<IdentityUserLogin<Guid>>().ToTable("UsersLogins");
    builder.Entity<IdentityUserToken<Guid>>().ToTable("UsersTokens");
    builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");

  }
}
