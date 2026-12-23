namespace SmartCampus.Core.DTOs;

public record BuildingStatDto(string BuildingId, string BuildingName, int Observations, double AverageRate);

public record SpaceStatDto(
    string SpaceId,
    string SpaceName,
    string SpaceCode,
    string BuildingId,
    int Observations,
    double AverageRate,
    double MaxRate);

public record HourStatDto(int Hour, int Observations, double AverageRate);

public record StatisticsDto(
    int PeriodDays,
    int TotalObservations,
    List<BuildingStatDto> Buildings,
    List<SpaceStatDto> Spaces,
    List<HourStatDto> Hours);
