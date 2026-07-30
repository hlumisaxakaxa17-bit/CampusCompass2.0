using System.ComponentModel.DataAnnotations;

namespace NMU.Core.DTOs.Auth;

public class LoginDto
{
    [Required]
    public string StudentNumber { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
