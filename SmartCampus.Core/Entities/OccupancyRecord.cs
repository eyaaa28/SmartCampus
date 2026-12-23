using SmartCampus.Core.Enums;

namespace SmartCampus.Core.Entities;

public class OccupancyRecord
{
    public string Id { get; set; } = string.Empty;
    public string SpaceId { get; set; } = string.Empty;
    public string? ReportId { get; set; }
    public string? SourceUserId { get; set; }
    public int? OccupancyCount { get; set; }
    public int Capacity { get; set; }
    public double? OccupancyRate { get; set; }
    public OccupancyLevel Level { get; set; }
    public RecordSource Source { get; set; }
    public DateTime ObservedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsValidated { get; set; }
}
