
using CustomerService.Domain.Entities;
using CustomerService.Infrastructure.Persistence;

namespace CustomerService.Infrastructure.Mapper;

public static class CustomerKycMapper
{
  public static CustomerKyc ToEntity(this CustomerKycEntity entity)
  {
    var domain = new CustomerKyc
    {
      Id = entity.Id,
      Sn = 0,
      CustomerId = entity.CustomerId,
      FirstName = entity.FirstName,
      LastName = entity.LastName,
      PhoneNo = entity.PhoneNo,
      Email = entity.Email,
      Address = entity.Address,

    };
    return domain;
  }


  public static CustomerKycEntity ToDomain(this CustomerKyc entity)
  {
    return CustomerKycEntity.Rehydrate(entity.Id, entity.FirstName, entity.LastName, entity.Email, entity.PhoneNo, entity.Address);
  }
}
