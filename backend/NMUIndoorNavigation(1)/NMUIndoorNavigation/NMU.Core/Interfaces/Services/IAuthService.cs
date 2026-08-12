using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.DTOs.Auth;

namespace NMU.Core.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);

    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
}
