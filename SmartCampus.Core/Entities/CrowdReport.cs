using SmartCampus.Core.Enums;

namespace SmartCampus.Core.Entities;

public class CrowdReport
{
    public string Id { get; set; } = string.Empty;
    public string SpaceId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public OccupancyLevel ReportedLevel { get; set; }
    public int? ReportedCount { get; set; }
    public string? Comment { get; set; }
    public ReportStatus Status { get; set; } = ReportStatus.Pending;
    public string? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewNote { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
