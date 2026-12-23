using SmartCampus.Core.DTOs;
using SmartCampus.Core.Exceptions;
using SmartCampus.Core.Interfaces;

namespace SmartCampus.Core.Services;

/// <summary>
/// Recommande les créneaux (jour + heure) où un espace est en moyenne le moins occupé,
/// à partir de l'historique des mesures validées.
/// </summary>
public class RecommendationService(
    IOccupancyRepository occupancy,
    ISpaceRepository spaces,
    TimeZoneInfo timeZone) : IRecommendationService
{
    public async Task<RecommendationDto> GetAsync(
        string spaceId, int days, int minObservations, int limit, CancellationToken ct = default)
    {
        days = Math.Clamp(days, 1, 365);
        minObservations = Math.Clamp(minObservations, 1, 100);
        limit = Math.Clamp(limit, 1, 20);

        var space = await spaces.GetByIdAsync(spaceId, ct)
            ?? throw new BusinessException(ErrorKind.NotFound, "Espace introuvable.");

        var now = DateTime.UtcNow;
        var records = await occupancy.ListAllAsync(space.Id, now.AddDays(-days), now, ct);

        var slots = records
            .Where(r => r.OccupancyRate is not null)
            .Select(r => (
                Local: TimeZoneInfo.ConvertTimeFromUtc(
                    DateTime.SpecifyKind(r.ObservedAt, DateTimeKind.Utc), timeZone),
                Rate: r.OccupancyRate!.Value))
            .GroupBy(x => (x.Local.DayOfWeek, x.Local.Hour))
            .Select(g => new
            {
                g.Key.DayOfWeek,
                g.Key.Hour,
                Count = g.Count(),
                Average = g.Average(x => x.Rate)
            })
            .Where(g => g.Count >= minObservations)
            .OrderBy(g => g.Average)
            .ThenByDescending(g => g.Count)
            .Take(limit)
            .Select(g => new TimeSlotDto(
                g.DayOfWeek,
                g.Hour,
                g.Hour + 1,
                Math.Round(g.Average, 1),
                OccupancyCalculator.LevelFromRate(g.Average),
                g.Count))
            .ToList();

        return new RecommendationDto(space.Id, days, minObservations, slots.Count == 0, slots);
    }
}
