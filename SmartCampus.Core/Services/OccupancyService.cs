using SmartCampus.Core.DTOs;
using SmartCampus.Core.Entities;
using SmartCampus.Core.Enums;
using SmartCampus.Core.Exceptions;
using SmartCampus.Core.Interfaces;

namespace SmartCampus.Core.Services;

public class OccupancyService(
    IOccupancyRepository occupancy,
    ISpaceRepository spaces,
    IAuditLogRepository audit) : IOccupancyService
{
    public async Task<OccupancyDto> GetCurrentAsync(string spaceId, CancellationToken ct = default)
    {
        var space = await GetSpaceAsync(spaceId, ct);
        var latest = await occupancy.GetLatestAsync(space.Id, ct);

        return latest is null
            ? new OccupancyDto(space.Id, OccupancyLevel.Unknown, null, null, space.Capacity, null, null)
            : ToDto(latest);
    }

    public async Task<List<OccupancyDto>> GetHistoryAsync(
        string spaceId, DateTime? from, DateTime? to, int limit, CancellationToken ct = default)
    {
        var space = await GetSpaceAsync(spaceId, ct);
        var list = await occupancy.ListAsync(space.Id, from, to, limit, ct);
        return list.Select(ToDto).ToList();
    }

    public async Task<OccupancyDto> RecordManualAsync(
        string spaceId, string userId, ManualOccupancyRequest request, CancellationToken ct = default)
    {
        var space = await GetSpaceAsync(spaceId, ct);

        if (request.OccupancyCount > space.Capacity)
            throw new BusinessException(ErrorKind.Validation,
                $"Le nombre de personnes ne peut pas dépasser la capacité ({space.Capacity}).");

        var (rate, level) = OccupancyCalculator.FromCount(request.OccupancyCount, space.Capacity);

        var record = await occupancy.CreateAsync(new OccupancyRecord
        {
            SpaceId = space.Id,
            SourceUserId = userId,
            OccupancyCount = request.OccupancyCount,
            Capacity = space.Capacity,
            OccupancyRate = rate,
            Level = level,
            Source = RecordSource.Manual,
            ObservedAt = DateTime.UtcNow,
            IsValidated = true
        }, ct);

        await audit.CreateAsync(new AuditLog
        {
            ActorUserId = userId,
            Action = "occupancy.manual",
            EntityType = "OccupancyRecord",
            EntityId = record.Id,
            Details = new Dictionary<string, string>
            {
                ["spaceId"] = space.Id,
                ["count"] = request.OccupancyCount.ToString()
            }
        }, ct);

        return ToDto(record);
    }

    private async Task<Space> GetSpaceAsync(string spaceId, CancellationToken ct) =>
        await spaces.GetByIdAsync(spaceId, ct)
            ?? throw new BusinessException(ErrorKind.NotFound, "Espace introuvable.");

    private static OccupancyDto ToDto(OccupancyRecord r) => new(
        r.SpaceId, r.Level, r.OccupancyRate, r.OccupancyCount, r.Capacity, r.ObservedAt, r.Source);
}
