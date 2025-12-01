
using System.Text.Json;
using CustomerService.Application.Dto;
using CustomerService.Application.Interfaces;

namespace CustomerService.Application.Services;

public class AccountService(IHttpClientFactory httpClientFactory, ILogger<AccountService> logger) : IAccountService
{
  public async Task<AccountServiceResponse> FetchCustomerAccount(Guid customerId)
  {
    try
    {
      var client = httpClientFactory.CreateClient("AccountService");

      var options = new JsonSerializerOptions
      {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
      };

      // Directly read JSON into the object
      var accountResponse = await client.GetFromJsonAsync<AccountServiceResponse>(
          $"/api/v1/Accounts/{customerId}/Customer",
          options
      );

      if (accountResponse is null)
      {
        return new AccountServiceResponse
        {
          success = false,
          message = "AccountService returned empty response"
        };
      }

      return accountResponse;
    }
    catch (Exception ex)
    {
      var message = ex.InnerException?.Message ?? ex.Message;
      logger.LogError(ex, "Error fetching customer accounts: {Message}", message);

      return new AccountServiceResponse
      {
        success = false,
        message = $"AccountService returned exception: {message}"
      };
    }
  }
}
