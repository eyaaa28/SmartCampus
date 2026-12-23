using SmartCampus.Core.Entities;

namespace SmartCampus.Core.Interfaces;

public interface IAuditLogRepository
{
    Task CreateAsync(AuditLog log, CancellationToken ct = default);
}
