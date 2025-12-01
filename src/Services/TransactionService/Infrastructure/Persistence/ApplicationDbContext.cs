

using Microsoft.EntityFrameworkCore;

namespace TransactionService.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
  public DbSet<Transaction> Transactions { get; set; }
  public DbSet<Ledger> Ledgers { get; set; }
  protected override void OnModelCreating(ModelBuilder builder)
  {
    base.OnModelCreating(builder);
    builder.Entity<Transaction>(entity =>
    {
      entity.Property(e => e.Id).ValueGeneratedNever();
      entity.Property(e => e.Sn).ValueGeneratedOnAdd();
      entity.Property(o => o.Amount).HasColumnType("decimal(18,2)");
      entity.HasMany(rp => rp.Ledgers).WithOne(r => r.Transaction).HasForeignKey(rp => rp.TransactionId).OnDelete(DeleteBehavior.Cascade);
    });

    builder.Entity<Ledger>(entity =>
    {
      entity.Property(e => e.Id).ValueGeneratedNever();
      entity.Property(e => e.Sn).ValueGeneratedOnAdd();
      entity.Property(o => o.Amount).HasColumnType("decimal(18,2)");
      entity.HasOne(rp => rp.Transaction).WithMany(r => r.Ledgers).HasForeignKey(rp => rp.TransactionId).OnDelete(DeleteBehavior.Cascade);
    });
  }
}
