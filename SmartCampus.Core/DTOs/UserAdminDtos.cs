using System.ComponentModel.DataAnnotations;
using SmartCampus.Core.Enums;

namespace SmartCampus.Core.DTOs;

public class UpdateRoleRequest
{
    [Required]
    public Role? Role { get; set; }
}

public class UpdateStatusRequest
{
    [Required]
    public bool? IsActive { get; set; }
}

public record UserAdminDto(
    string Id, string FullName, string Email, Role Role, bool IsActive, DateTime CreatedAt);
