

using CustomerService.Domain.Entities;
using CustomerService.Infrastructure.Persistence;

namespace CustomerService.Infrastructure.Mapper;

public static class CustomerMapper
{
  public static Customer ToEntity(this CustomerEntity entity)
  {
    var domain = new Customer
    {
      Id = entity.Id,
      CustomerType = entity.CustomerType,
      BusinessName = entity.BusinessName,
      PhoneNo = entity.PhoneNo,
      Email = entity.Email,
      Address = entity.Address,
      IsActive = entity.IsActive,
      CreatedAt = entity.CreatedAt,
      UpdatedAt = entity.UpdatedAt,
    };

    return domain;
  }

  public static CustomerEntity ToDomain(this Customer entity)
  {
    return CustomerEntity.Rehydrate(entity.Id, entity.CustomerType, entity.BusinessName, entity.Email, entity.PhoneNo, entity.Address);
  }

  public static List<CustomerEntity> ToDomains(this IEnumerable<Customer> entities)
  {
    return [.. entities.Select(e => e.ToDomain())];
  }
}
