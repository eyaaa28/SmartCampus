using SmartCampus.Core.DTOs;
using SmartCampus.Core.Enums;

namespace SmartCampus.Core.Interfaces;

public interface IUserService
{
    Task<List<UserAdminDto>> ListAsync(CancellationToken ct = default);
    Task<UserAdminDto> UpdateRoleAsync(string actorId, string targetId, Role role, CancellationToken ct = default);
    Task<UserAdminDto> SetActiveAsync(string actorId, string targetId, bool isActive, CancellationToken ct = default);
}
