using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using NMU.Core.DTOs.Auth;
using NMU.Core.Entities;
using NMU.Core.Interfaces.Repositories;
using NMU.Core.Interfaces.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace NMU.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _repository;
    private readonly IConfiguration _configuration;
    private readonly PasswordHasher<string> _passwordHasher;

    public AuthService(
        IUserRepository repository,
        IConfiguration configuration)
    {
        _repository = repository;
        _configuration = configuration;
        _passwordHasher = new PasswordHasher<string>();
    }

    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                Convert.ToDouble(_configuration["Jwt:DurationInMinutes"])),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var existingUser =
            await _repository.GetByStudentNumberAsync(dto.StudentNumber);

        if (existingUser != null)
            throw new Exception("Student already exists.");

        var user = new User
        {
            StudentNumber = dto.StudentNumber,
            FullName = dto.FullName,
            Email = dto.Email,
            Role = "Student"
        };

        user.PasswordHash =
            _passwordHasher.HashPassword(dto.StudentNumber, dto.Password);

        await _repository.AddAsync(user);

        return new AuthResponseDto
        {
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            Token = GenerateJwtToken(user)
        };
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        Console.WriteLine($"Student Number entered: {dto.StudentNumber}");
        Console.WriteLine($"Password entered: {dto.Password}");

        var user = await _repository.GetByStudentNumberAsync(dto.StudentNumber);

        if (user == null)
        {
            Console.WriteLine("User NOT FOUND.");
            return null;
        }

        Console.WriteLine($"User found: {user.FullName}");
        Console.WriteLine($"Stored hash: {user.PasswordHash}");

        var result = _passwordHasher.VerifyHashedPassword(
            dto.StudentNumber,
            user.PasswordHash,
            dto.Password);

        Console.WriteLine($"Verification Result: {result}");

        if (result == PasswordVerificationResult.Failed)
        {
            Console.WriteLine("PASSWORD FAILED");
            return null;
        }

        Console.WriteLine("LOGIN SUCCESS");

        return new AuthResponseDto
        {
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            Token = GenerateJwtToken(user)
        };
    }
}
