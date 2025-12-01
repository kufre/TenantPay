using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AccountService.Application.Dto;

public record AccountNameEnquire(string AccountNo)
{

}

public record TransferAccountRequest(Guid CustomerId, string SourcAccounte, string DestinationAccount, decimal Amount, string Narration, string Currency);

