using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AuthService.Application.Dto;

public record UserLoginResponse(string FullName, string? Email, string? AccessToken, List<string>? Role);

