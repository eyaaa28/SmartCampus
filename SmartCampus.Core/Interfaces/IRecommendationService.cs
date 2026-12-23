using SmartCampus.Core.DTOs;

namespace SmartCampus.Core.Interfaces;

public interface IRecommendationService
{
    Task<RecommendationDto> GetAsync(
        string spaceId, int days, int minObservations, int limit, CancellationToken ct = default);
}
