

namespace CustomerService.Application.Dto;

public record CreateCustomerRequest(
  string CustomerType,
  string BusinessName,
  string Email,
  string PhoneNo,
  string Address,
  string FirstName,
  string LastName,
  string IdType,
  string IdNumber,
  string Country
);
