

namespace AccountService.Application.Dto;

public record TransferResponse(Guid Id);

public record CustomerAccountResponse(string? AccountName, string? AccountNo, decimal Balance, string? Currency);