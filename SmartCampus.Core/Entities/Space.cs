using SmartCampus.Core.Enums;

namespace SmartCampus.Core.Entities;

public class Space
{
    public string Id { get; set; } = string.Empty;
    public string BuildingId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public SpaceType Type { get; set; }
    public int Floor { get; set; }
    public int Capacity { get; set; }
    public List<string> Equipment { get; set; } = [];
    public SpaceStatus Status { get; set; } = SpaceStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
