
using AuthService.Domain;
using AuthService.Infrastructure.Persistence;
using Shared.Enums;

namespace AuthService.Infrastructure.Mapper;

public static class UserMapper
{
  public static ApplicationUser ToEntity(this UserEntity entity)
  {
    var email = entity.Email.Split('@')[0];
    var domain = new ApplicationUser
    {
      Id = entity.Id,
      FirstName = entity.FirstName,
      LastName = entity.LastName,
      Email = entity.Email,
      UserName = entity.Email.Split('@')[0],
      CustomerId = entity.CustomerId,
      Status = (int)UserStatus.Pending,
      SecurityStamp = Guid.NewGuid().ToString(),
      ActivationCode = entity.ActivationCode,
      ActivationCodeExpiry = entity.ActivationCodeExpiry,
    };

    return domain;
  }
}
