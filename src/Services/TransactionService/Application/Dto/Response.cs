

using Shared.ValueObject;

namespace TransactionService.Application.Dto;

public record TransactionResponse(
  Guid Id,
  string? AccountNo,
  string? AccountName,
  string? BeneficairyAccountNo,
  string? BeneficairyAccountName,
  Money? Amount
);

