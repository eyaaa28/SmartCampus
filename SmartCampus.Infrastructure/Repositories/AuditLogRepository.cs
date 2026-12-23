using MongoDB.Driver;
using SmartCampus.Core.Entities;
using SmartCampus.Core.Interfaces;
using SmartCampus.Infrastructure.Persistence;

namespace SmartCampus.Infrastructure.Repositories;

public class AuditLogRepository(MongoDbContext db) : IAuditLogRepository
{
    public async Task CreateAsync(AuditLog log, CancellationToken ct = default)
    {
        await db.AuditLogs.InsertOneAsync(log, cancellationToken: ct);
    }
}
