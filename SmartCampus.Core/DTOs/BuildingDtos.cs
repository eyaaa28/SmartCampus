using System.ComponentModel.DataAnnotations;

namespace SmartCampus.Core.DTOs;

public class BuildingRequest
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Location { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}

public record BuildingDto(
    string Id, string Name, string Code, string Location, string? Description, bool IsActive);
