using SmartCampus.Core.DTOs;
using SmartCampus.Core.Entities;
using SmartCampus.Core.Enums;
using SmartCampus.Core.Interfaces;

namespace SmartCampus.Tests.Fakes;

public static class Ids
{
    public static string New() => Guid.NewGuid().ToString("N")[..24];
}

public class FakeUserRepository : IUserRepository
{
    public List<User> Items { get; } = [];

    public User Add(User user)
    {
        if (string.IsNullOrEmpty(user.Id)) user.Id = Ids.New();
        user.Email = user.Email.Trim().ToLowerInvariant();
        Items.Add(user);
        return user;
    }

    public Task<User?> GetByIdAsync(string id, CancellationToken ct = default)
        => Task.FromResult(Items.FirstOrDefault(u => u.Id == id));

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return Task.FromResult(Items.FirstOrDefault(u => u.Email == normalized));
    }

    public Task<List<User>> ListAsync(CancellationToken ct = default)
        => Task.FromResult(Items.ToList());

    public Task<User> CreateAsync(User user, CancellationToken ct = default)
        => Task.FromResult(Add(user));

    public Task UpdateAsync(User user, CancellationToken ct = default)
        => Task.CompletedTask;
}

public class FakeSpaceRepository : ISpaceRepository
{
    public List<Space> Items { get; } = [];

    public Space Add(Space space)
    {
        if (string.IsNullOrEmpty(space.Id)) space.Id = Ids.New();
        Items.Add(space);
        return space;
    }

    public Task<Space?> GetByIdAsync(string id, CancellationToken ct = default)
        => Task.FromResult(Items.FirstOrDefault(s => s.Id == id));

    public Task<List<Space>> SearchAsync(SpaceFilter filter, CancellationToken ct = default)
        => Task.FromResult(Items.ToList());

    public Task<Space> CreateAsync(Space space, CancellationToken ct = default)
        => Task.FromResult(Add(space));

    public Task UpdateAsync(Space space, CancellationToken ct = default)
        => Task.CompletedTask;
}

public class FakeCrowdReportRepository : ICrowdReportRepository
{
    public List<CrowdReport> Items { get; } = [];

    public Task<CrowdReport?> GetByIdAsync(string id, CancellationToken ct = default)
        => Task.FromResult(Items.FirstOrDefault(r => r.Id == id));

    public Task<CrowdReport> CreateAsync(CrowdReport report, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(report.Id)) report.Id = Ids.New();
        Items.Add(report);
        return Task.FromResult(report);
    }

    public Task<bool> HasPendingAsync(string userId, string spaceId, CancellationToken ct = default)
        => Task.FromResult(Items.Any(r =>
            r.UserId == userId && r.SpaceId == spaceId && r.Status == ReportStatus.Pending));

    public Task<List<CrowdReport>> ListAsync(ReportFilter filter, CancellationToken ct = default)
    {
        var query = Items.AsEnumerable();
        if (filter.Status is not null) query = query.Where(r => r.Status == filter.Status);
        if (!string.IsNullOrWhiteSpace(filter.SpaceId)) query = query.Where(r => r.SpaceId == filter.SpaceId);
        if (!string.IsNullOrWhiteSpace(filter.UserId)) query = query.Where(r => r.UserId == filter.UserId);
        return Task.FromResult(query.ToList());
    }

    public Task<CrowdReport?> TryReviewAsync(
        string id, ReportStatus newStatus, string reviewerId, string? note, CancellationToken ct = default)
    {
        var report = Items.FirstOrDefault(r => r.Id == id);
        if (report is null || report.Status != ReportStatus.Pending)
            return Task.FromResult<CrowdReport?>(null);

        report.Status = newStatus;
        report.ReviewedBy = reviewerId;
        report.ReviewedAt = DateTime.UtcNow;
        report.ReviewNote = note;
        return Task.FromResult<CrowdReport?>(report);
    }
}

public class FakeOccupancyRepository : IOccupancyRepository
{
    public List<OccupancyRecord> Items { get; } = [];

    public Task<OccupancyRecord> CreateAsync(OccupancyRecord record, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(record.Id)) record.Id = Ids.New();
        Items.Add(record);
        return Task.FromResult(record);
    }

    public Task<OccupancyRecord?> GetLatestAsync(string spaceId, CancellationToken ct = default)
        => Task.FromResult(Items
            .Where(r => r.SpaceId == spaceId && r.IsValidated)
            .OrderByDescending(r => r.ObservedAt)
            .FirstOrDefault());

    public Task<List<OccupancyRecord>> ListAsync(
        string spaceId, DateTime? from, DateTime? to, int limit, CancellationToken ct = default)
        => Task.FromResult(Items
            .Where(r => r.SpaceId == spaceId && r.IsValidated)
            .Where(r => from is null || r.ObservedAt >= from)
            .Where(r => to is null || r.ObservedAt <= to)
            .OrderByDescending(r => r.ObservedAt)
            .Take(limit)
            .ToList());

    public Task<List<OccupancyRecord>> ListAllAsync(
        string? spaceId, DateTime from, DateTime to, CancellationToken ct = default)
        => Task.FromResult(Items
            .Where(r => r.IsValidated && r.ObservedAt >= from && r.ObservedAt <= to)
            .Where(r => spaceId is null || r.SpaceId == spaceId)
            .OrderBy(r => r.ObservedAt)
            .ToList());
}

public class FakeAuditLogRepository : IAuditLogRepository
{
    public List<AuditLog> Items { get; } = [];

    public Task CreateAsync(AuditLog log, CancellationToken ct = default)
    {
        Items.Add(log);
        return Task.CompletedTask;
    }
}

public class FakePasswordHasher : IPasswordHasher
{
    public string Hash(string password) => "hash:" + password;
    public bool Verify(string password, string hash) => hash == "hash:" + password;
}

public class FakeTokenService : ITokenService
{
    public TokenResult CreateToken(User user)
        => new("token-" + user.Email, DateTime.UtcNow.AddHours(1));
}
