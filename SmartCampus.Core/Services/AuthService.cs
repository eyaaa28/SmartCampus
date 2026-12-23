using SmartCampus.Core.DTOs;
using SmartCampus.Core.Entities;
using SmartCampus.Core.Enums;
using SmartCampus.Core.Exceptions;
using SmartCampus.Core.Interfaces;

namespace SmartCampus.Core.Services;

public class AuthService(
    IUserRepository users,
    IPasswordHasher hasher,
    ITokenService tokens) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var fullName = request.FullName.Trim();
        var email = request.Email.Trim().ToLowerInvariant();

        if (fullName.Length == 0)
            throw new BusinessException(ErrorKind.Validation, "Le nom complet est obligatoire.");

        if (request.Password.Length < 8
            || !request.Password.Any(char.IsLetter)
            || !request.Password.Any(char.IsDigit))
            throw new BusinessException(ErrorKind.Validation,
                "Le mot de passe doit contenir au moins 8 caractères, dont une lettre et un chiffre.");

        if (await users.GetByEmailAsync(email, ct) is not null)
            throw new BusinessException(ErrorKind.Conflict, "Un compte existe déjà avec cet e-mail.");

        var user = new User
        {
            FullName = fullName,
            Email = email,
            PasswordHash = hasher.Hash(request.Password),
            Role = Role.Student
        };

        await users.CreateAsync(user, ct);
        return BuildResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await users.GetByEmailAsync(request.Email, ct);

        if (user is null || !hasher.Verify(request.Password, user.PasswordHash))
            throw new BusinessException(ErrorKind.Unauthorized, "E-mail ou mot de passe incorrect.");

        if (!user.IsActive)
            throw new BusinessException(ErrorKind.Forbidden, "Ce compte est désactivé.");

        return BuildResponse(user);
    }

    public async Task<UserDto> GetProfileAsync(string userId, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(userId, ct)
            ?? throw new BusinessException(ErrorKind.NotFound, "Utilisateur introuvable.");

        return ToDto(user);
    }

    private AuthResponse BuildResponse(User user)
    {
        var token = tokens.CreateToken(user);
        return new AuthResponse(token.Token, token.ExpiresAt, ToDto(user));
    }

    private static UserDto ToDto(User user) =>
        new(user.Id, user.FullName, user.Email, user.Role);
}
