
using AccountService.Domain.Entities;
using AccountService.Infrastructure.Persistence;
using Shared.ValueObject;

namespace AccountService.Infrastructure.Mappers;

public static class AccountMapper
{
  public static Account ToEntity(this AccountEntity entity)
  {
    var domain = new Account
    {
      Id = entity.Id,
      CustomerId = entity.CustomerId,
      AccountNumber = entity.AccountNumber,
      AccountName = entity.AccountName,
      Balance = entity.Balance!.Amount,
      Currency = entity.Currency,
      Status = entity.Status,
      AccountType = entity.AccountType,
      IsActive = true,
      CreatedAt = entity.CreatedAt,
      UpdatedAt = entity.UpdatedAt,
    };

    return domain;
  }

  public static AccountEntity ToDomain(this Account entity)
  {
    var money = Money.Create(entity.Balance!.Value, entity.Currency!);
    return AccountEntity.Rehydrate(entity.Id, entity.CustomerId, entity.AccountNumber, entity.AccountName, entity.Currency, money.Value, entity.Status);
  }

  public static List<AccountEntity> ToEntityList(this IEnumerable<Account> entities)
  {
    return [.. entities.Select(e => e.ToDomain())];
  }
}
