using SmartCampus.Core.DTOs;
using SmartCampus.Core.Entities;
using SmartCampus.Core.Enums;
using SmartCampus.Core.Exceptions;
using SmartCampus.Core.Interfaces;

namespace SmartCampus.Core.Services;

public class UserService(IUserRepository users, IAuditLogRepository audit) : IUserService
{
    public async Task<List<UserAdminDto>> ListAsync(CancellationToken ct = default)
    {
        var list = await users.ListAsync(ct);
        return list.Select(ToDto).ToList();
    }

    public async Task<UserAdminDto> UpdateRoleAsync(
        string actorId, string targetId, Role role, CancellationToken ct = default)
    {
        if (!Enum.IsDefined(role))
            throw new BusinessException(ErrorKind.Validation, "Rôle invalide.");

        if (string.Equals(actorId, targetId, StringComparison.OrdinalIgnoreCase))
            throw new BusinessException(ErrorKind.Validation, "Vous ne pouvez pas modifier votre propre rôle.");

        var user = await users.GetByIdAsync(targetId, ct)
            ?? throw new BusinessException(ErrorKind.NotFound, "Utilisateur introuvable.");

        var previous = user.Role;
        user.Role = role;
        await users.UpdateAsync(user, ct);

        await audit.CreateAsync(new AuditLog
        {
            ActorUserId = actorId,
            Action = "user.role_changed",
            EntityType = "User",
            EntityId = user.Id,
            Details = new Dictionary<string, string>
            {
                ["from"] = previous.ToString(),
                ["to"] = role.ToString()
            }
        }, ct);

        return ToDto(user);
    }

    public async Task<UserAdminDto> SetActiveAsync(
        string actorId, string targetId, bool isActive, CancellationToken ct = default)
    {
        if (string.Equals(actorId, targetId, StringComparison.OrdinalIgnoreCase))
            throw new BusinessException(ErrorKind.Validation, "Vous ne pouvez pas modifier l'état de votre propre compte.");

        var user = await users.GetByIdAsync(targetId, ct)
            ?? throw new BusinessException(ErrorKind.NotFound, "Utilisateur introuvable.");

        user.IsActive = isActive;
        await users.UpdateAsync(user, ct);

        await audit.CreateAsync(new AuditLog
        {
            ActorUserId = actorId,
            Action = isActive ? "user.activated" : "user.deactivated",
            EntityType = "User",
            EntityId = user.Id
        }, ct);

        return ToDto(user);
    }

    private static UserAdminDto ToDto(User u) =>
        new(u.Id, u.FullName, u.Email, u.Role, u.IsActive, u.CreatedAt);
}
