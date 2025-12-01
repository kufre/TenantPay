

namespace CustomerService.Application.Dto;


public record CustomerKycResponse(Guid Id, string Name);

public class AccountServiceResponse
{
  public bool success { get; set; }
  public string? message { get; set; }
  public List<CustomerAccount>? data { get; set; }
}

public class CustomerAccount
{
  public string? AccountName { get; set; }
  public string? AccountNo { get; set; }
  public decimal? Balance { get; set; }
  public string? Currency { get; set; }
}

public record CustomerResponse(Guid Id, string BusinesName, string CustomerType, string Email, string Phone, CustomerKycResponse kyc);
public record CustomerNoKycResponse(Guid Id, string? BusinesName, string? CustomerType, string? Email, string? Phone);

public record CustomerAccountResponse(Guid Id, string? BusinesName, string? CustomerType, string? Email, string? Phone, List<CustomerAccount>? Accounts);
