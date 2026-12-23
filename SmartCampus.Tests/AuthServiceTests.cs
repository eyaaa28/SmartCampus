using SmartCampus.Core.DTOs;
using SmartCampus.Core.Enums;
using SmartCampus.Core.Exceptions;
using SmartCampus.Core.Services;
using SmartCampus.Tests.Fakes;
using Xunit;

namespace SmartCampus.Tests;

public class AuthServiceTests
{
    private readonly FakeUserRepository _users = new();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _service = new AuthService(_users, new FakePasswordHasher(), new FakeTokenService());
    }

    private static RegisterRequest ValidRegistration(string email = "test@example.com") => new()
    {
        FullName = "Etudiant Test",
        Email = email,
        Password = "Motdepasse1"
    };

    private static async Task AssertKindAsync(ErrorKind kind, Func<Task> action)
    {
        var ex = await Assert.ThrowsAsync<BusinessException>(action);
        Assert.Equal(kind, ex.Kind);
    }

    [Fact]
    public async Task Register_CreatesStudentWithHashedPassword()
    {
        var response = await _service.RegisterAsync(ValidRegistration());

        Assert.Equal(Role.Student, response.User.Role);
        Assert.False(string.IsNullOrEmpty(response.Token));

        var stored = Assert.Single(_users.Items);
        Assert.NotEqual("Motdepasse1", stored.PasswordHash);
    }

    [Fact]
    public async Task Register_NormalizesEmail()
    {
        await _service.RegisterAsync(ValidRegistration("  Test@Example.COM "));

        Assert.Equal("test@example.com", Assert.Single(_users.Items).Email);
    }

    [Fact]
    public async Task Register_DuplicateEmail_ThrowsConflict()
    {
        await _service.RegisterAsync(ValidRegistration());

        await AssertKindAsync(ErrorKind.Conflict,
            () => _service.RegisterAsync(ValidRegistration("TEST@example.com")));
    }

    [Theory]
    [InlineData("short1")]
    [InlineData("onlyletters")]
    [InlineData("12345678")]
    public async Task Register_WeakPassword_ThrowsValidation(string password)
    {
        var request = ValidRegistration();
        request.Password = password;

        await AssertKindAsync(ErrorKind.Validation, () => _service.RegisterAsync(request));
        Assert.Empty(_users.Items);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsToken()
    {
        await _service.RegisterAsync(ValidRegistration());

        var response = await _service.LoginAsync(
            new LoginRequest { Email = "test@example.com", Password = "Motdepasse1" });

        Assert.Equal("test@example.com", response.User.Email);
        Assert.False(string.IsNullOrEmpty(response.Token));
    }

    [Fact]
    public async Task Login_WrongPassword_ThrowsUnauthorized()
    {
        await _service.RegisterAsync(ValidRegistration());

        await AssertKindAsync(ErrorKind.Unauthorized, () => _service.LoginAsync(
            new LoginRequest { Email = "test@example.com", Password = "MauvaisMotDePasse1" }));
    }

    [Fact]
    public async Task Login_UnknownEmail_ThrowsUnauthorized()
    {
        await AssertKindAsync(ErrorKind.Unauthorized, () => _service.LoginAsync(
            new LoginRequest { Email = "inconnu@example.com", Password = "Motdepasse1" }));
    }

    [Fact]
    public async Task Login_InactiveUser_ThrowsForbidden()
    {
        await _service.RegisterAsync(ValidRegistration());
        _users.Items[0].IsActive = false;

        await AssertKindAsync(ErrorKind.Forbidden, () => _service.LoginAsync(
            new LoginRequest { Email = "test@example.com", Password = "Motdepasse1" }));
    }
}
