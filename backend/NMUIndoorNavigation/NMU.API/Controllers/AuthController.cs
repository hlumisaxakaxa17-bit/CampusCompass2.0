using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NMU.Core.DTOs.Auth;
using NMU.Core.Interfaces.Services;

namespace NMU.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        try
        {
            var result = await _service.RegisterAsync(dto);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var result = await _service.LoginAsync(dto);

        if (result == null)
            return Unauthorized("Invalid student number or password.");

        return Ok(result);
    }
}
