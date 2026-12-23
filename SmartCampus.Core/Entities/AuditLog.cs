namespace SmartCampus.Core.Entities;

public class AuditLog
{
    public string Id { get; set; } = string.Empty;
    public string ActorUserId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public Dictionary<string, string> Details { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
