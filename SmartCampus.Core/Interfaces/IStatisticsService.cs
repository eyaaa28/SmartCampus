using SmartCampus.Core.DTOs;

namespace SmartCampus.Core.Interfaces;

public interface IStatisticsService
{
    Task<StatisticsDto> GetAsync(int days, string? buildingId, CancellationToken ct = default);
}
