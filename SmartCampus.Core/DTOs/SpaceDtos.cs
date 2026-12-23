using System.ComponentModel.DataAnnotations;
using SmartCampus.Core.Enums;

namespace SmartCampus.Core.DTOs;

public class SpaceRequest
{
    [Required]
    public string BuildingId { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Code { get; set; } = string.Empty;

    public SpaceType Type { get; set; }

    public int Floor { get; set; }

    [Range(1, 10000)]
    public int Capacity { get; set; }

    public List<string> Equipment { get; set; } = [];

    public SpaceStatus Status { get; set; } = SpaceStatus.Open;
}

public record SpaceDto(
    string Id,
    string BuildingId,
    string Name,
    string Code,
    SpaceType Type,
    int Floor,
    int Capacity,
    List<string> Equipment,
    SpaceStatus Status);
