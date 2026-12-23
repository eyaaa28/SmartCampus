using System.ComponentModel.DataAnnotations;
using SmartCampus.Core.Enums;

namespace SmartCampus.Core.DTOs;

public class ManualOccupancyRequest
{
    [Range(0, 100000)]
    public int OccupancyCount { get; set; }
}

public record OccupancyDto(
    string SpaceId,
    OccupancyLevel Level,
    double? OccupancyRate,
    int? OccupancyCount,
    int Capacity,
    DateTime? ObservedAt,
    RecordSource? Source);
