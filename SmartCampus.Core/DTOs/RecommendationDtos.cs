using SmartCampus.Core.Enums;

namespace SmartCampus.Core.DTOs;

public record TimeSlotDto(
    DayOfWeek DayOfWeek,
    int StartHour,
    int EndHour,
    double AverageRate,
    OccupancyLevel Level,
    int Observations);

public record RecommendationDto(
    string SpaceId,
    int PeriodDays,
    int MinObservations,
    bool InsufficientData,
    List<TimeSlotDto> BestSlots);
