
using Microsoft.EntityFrameworkCore;

namespace AccountService.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
  public DbSet<Account> Accounts { get; set; }

  protected override void OnModelCreating(ModelBuilder builder)
  {
    base.OnModelCreating(builder);
    builder.Entity<Account>(entity =>
    {
      entity.Property(e => e.Id).ValueGeneratedNever();
      entity.Property(e => e.Sn).ValueGeneratedOnAdd();
      entity.Property(o => o.Balance).HasColumnType("decimal(18,2)");
    });
  }
}
