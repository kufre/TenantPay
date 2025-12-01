
using CustomerService.Application.Interfaces;
using CustomerService.Domain.Entities;
using CustomerService.Infrastructure.Mapper;
using CustomerService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CustomerService.Infrastructure.Repositories;

public class CustomerRepository(ApplicationDbContext context) : ICustomerRepository
{
  public async Task AddAsync(CustomerEntity customer, CancellationToken ct = default)
  {
    var cm = customer.ToEntity();
    await context.Customers.AddAsync(cm, ct);
  }

  public async Task<bool> CheckDuplicate(string email, CancellationToken ct)
  {
    return await context.Customers.AnyAsync(ctx => ctx.Email!.Trim().ToLower().Equals(email), ct);
  }

  public async Task<CustomerEntity?> FetchCustomer(Guid id, CancellationToken ct)
  {
    var customer = await context.Customers.SingleOrDefaultAsync(ctx => ctx.Id == id, ct);
    return customer?.ToDomain();
  }

  public async Task<List<CustomerEntity>> FetchCustomers(CancellationToken ct)
  {
    var customer = await context.Customers.AsNoTracking().ToListAsync(ct);
    return customer.ToDomains();
  }

  public async Task<CustomerEntity?> FindByEmailAsync(string email, CancellationToken ct)
  {
    var result = await context.Customers.FirstOrDefaultAsync(ctx => ctx.Email!.Equals(email), ct);
    return result?.ToDomain();
  }
}
