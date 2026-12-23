using SmartCampus.Core.DTOs;
using SmartCampus.Core.Entities;
using SmartCampus.Core.Exceptions;
using SmartCampus.Core.Interfaces;

namespace SmartCampus.Core.Services;

public class StatisticsService(
    IOccupancyRepository occupancy,
    ISpaceRepository spaces,
    IBuildingRepository buildings,
    TimeZoneInfo timeZone) : IStatisticsService
{
    public async Task<StatisticsDto> GetAsync(int days, string? buildingId, CancellationToken ct = default)
    {
        days = Math.Clamp(days, 1, 365);

        if (!string.IsNullOrWhiteSpace(buildingId)
            && await buildings.GetByIdAsync(buildingId, ct) is null)
            throw new BusinessException(ErrorKind.NotFound, "Bâtiment introuvable.");

        var spaceMap = await LoadSpacesAsync(buildingId, ct);
        var buildingNames = (await buildings.ListAsync(false, ct))
            .ToDictionary(b => b.Id, b => b.Name);

        var now = DateTime.UtcNow;
        var records = (await occupancy.ListAllAsync(null, now.AddDays(-days), now, ct))
            .Where(r => r.OccupancyRate is not null && spaceMap.ContainsKey(r.SpaceId))
            .ToList();

        var spaceStats = records
            .GroupBy(r => r.SpaceId)
            .Select(g =>
            {
                var space = spaceMap[g.Key];
                return new SpaceStatDto(
                    space.Id, space.Name, space.Code, space.BuildingId,
                    g.Count(),
                    Math.Round(g.Average(r => r.OccupancyRate!.Value), 1),
                    g.Max(r => r.OccupancyRate!.Value));
            })
            .OrderByDescending(s => s.AverageRate)
            .ToList();

        var buildingStats = records
            .GroupBy(r => spaceMap[r.SpaceId].BuildingId)
            .Select(g => new BuildingStatDto(
                g.Key,
                buildingNames.GetValueOrDefault(g.Key, "Bâtiment inconnu"),
                g.Count(),
                Math.Round(g.Average(r => r.OccupancyRate!.Value), 1)))
            .OrderByDescending(b => b.AverageRate)
            .ToList();

        var hourStats = records
            .GroupBy(r => TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.SpecifyKind(r.ObservedAt, DateTimeKind.Utc), timeZone).Hour)
            .OrderBy(g => g.Key)
            .Select(g => new HourStatDto(
                g.Key, g.Count(), Math.Round(g.Average(r => r.OccupancyRate!.Value), 1)))
            .ToList();

        return new StatisticsDto(days, records.Count, buildingStats, spaceStats, hourStats);
    }

    private async Task<Dictionary<string, Space>> LoadSpacesAsync(string? buildingId, CancellationToken ct)
    {
        var result = new Dictionary<string, Space>();

        for (var page = 1; ; page++)
        {
            var batch = await spaces.SearchAsync(
                new SpaceFilter { BuildingId = buildingId, Page = page, PageSize = 200 }, ct);

            foreach (var space in batch)
                result[space.Id] = space;

            if (batch.Count < 200) break;
        }

        return result;
    }
}
