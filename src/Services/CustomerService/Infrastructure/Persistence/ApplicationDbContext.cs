
using Microsoft.EntityFrameworkCore;

namespace CustomerService.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
  public DbSet<Customer> Customers { get; set; }
  public DbSet<CustomerKyc> CustomerKycs { get; set; }

  protected override void OnModelCreating(ModelBuilder builder)
  {
    base.OnModelCreating(builder);
    builder.Entity<Customer>(entity =>
    {
      entity.Property(e => e.Id).ValueGeneratedNever();
      entity.Property(e => e.Sn).ValueGeneratedOnAdd();
    });

    builder.Entity<CustomerKyc>(entity =>
    {
      entity.Property(e => e.Id).ValueGeneratedNever();
      entity.Property(e => e.Sn).ValueGeneratedOnAdd();
    });
  }
}
