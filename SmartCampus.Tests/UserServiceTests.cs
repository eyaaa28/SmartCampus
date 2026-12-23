using SmartCampus.Core.Entities;
using SmartCampus.Core.Enums;
using SmartCampus.Core.Exceptions;
using SmartCampus.Core.Services;
using SmartCampus.Tests.Fakes;
using Xunit;

namespace SmartCampus.Tests;

public class UserServiceTests
{
    private readonly FakeUserRepository _users = new();
    private readonly FakeAuditLogRepository _audit = new();
    private readonly UserService _service;
    private readonly User _admin;
    private readonly User _student;

    public UserServiceTests()
    {
        _service = new UserService(_users, _audit);
        _admin = _users.Add(new User { FullName = "Admin", Email = "admin@example.com", Role = Role.Admin });
        _student = _users.Add(new User { FullName = "Etudiant", Email = "test@example.com", Role = Role.Student });
    }

    private static async Task AssertKindAsync(ErrorKind kind, Func<Task> action)
    {
        var ex = await Assert.ThrowsAsync<BusinessException>(action);
        Assert.Equal(kind, ex.Kind);
    }

    [Fact]
    public async Task UpdateRole_ChangesRoleAndWritesAudit()
    {
        var result = await _service.UpdateRoleAsync(_admin.Id, _student.Id, Role.CampusManager);

        Assert.Equal(Role.CampusManager, result.Role);
        Assert.Equal(Role.CampusManager, _student.Role);

        var log = Assert.Single(_audit.Items);
        Assert.Equal("user.role_changed", log.Action);
        Assert.Equal("Student", log.Details["from"]);
        Assert.Equal("CampusManager", log.Details["to"]);
    }

    [Fact]
    public async Task UpdateRole_OnOwnAccount_ThrowsValidation()
    {
        await AssertKindAsync(ErrorKind.Validation,
            () => _service.UpdateRoleAsync(_admin.Id, _admin.Id, Role.Student));

        Assert.Equal(Role.Admin, _admin.Role);
    }

    [Fact]
    public async Task UpdateRole_UnknownUser_ThrowsNotFound()
    {
        await AssertKindAsync(ErrorKind.NotFound,
            () => _service.UpdateRoleAsync(_admin.Id, "inconnu", Role.Student));
    }

    [Fact]
    public async Task SetActive_False_DeactivatesAndWritesAudit()
    {
        var result = await _service.SetActiveAsync(_admin.Id, _student.Id, false);

        Assert.False(result.IsActive);
        Assert.False(_student.IsActive);
        Assert.Equal("user.deactivated", Assert.Single(_audit.Items).Action);
    }

    [Fact]
    public async Task SetActive_OnOwnAccount_ThrowsValidation()
    {
        await AssertKindAsync(ErrorKind.Validation,
            () => _service.SetActiveAsync(_admin.Id, _admin.Id, false));

        Assert.True(_admin.IsActive);
    }
}
