using SmartCampus.Core.DTOs;

namespace SmartCampus.Core.Interfaces;

public interface IOccupancyService
{
    Task<OccupancyDto> GetCurrentAsync(string spaceId, CancellationToken ct = default);
    Task<List<OccupancyDto>> GetHistoryAsync(
        string spaceId, DateTime? from, DateTime? to, int limit, CancellationToken ct = default);
    Task<OccupancyDto> RecordManualAsync(
        string spaceId, string userId, ManualOccupancyRequest request, CancellationToken ct = default);
}
