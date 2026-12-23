using System.ComponentModel.DataAnnotations;
using SmartCampus.Core.Enums;

namespace SmartCampus.Core.DTOs;

public class RegisterRequest
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8), MaxLength(100)]
    public string Password { get; set; } = string.Empty;
}

public class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public record UserDto(string Id, string FullName, string Email, Role Role);

public record TokenResult(string Token, DateTime ExpiresAt);

public record AuthResponse(string Token, DateTime ExpiresAt, UserDto User);
