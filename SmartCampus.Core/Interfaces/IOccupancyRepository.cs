using SmartCampus.Core.Entities;

namespace SmartCampus.Core.Interfaces;

public interface IOccupancyRepository
{
    Task<OccupancyRecord> CreateAsync(OccupancyRecord record, CancellationToken ct = default);
    Task<OccupancyRecord?> GetLatestAsync(string spaceId, CancellationToken ct = default);
    Task<List<OccupancyRecord>> ListAsync(
        string spaceId, DateTime? from, DateTime? to, int limit, CancellationToken ct = default);

    /// <summary>
    /// Toutes les mesures validées d'une période (pour les recommandations et statistiques).
    /// spaceId = null : tous les espaces.
    /// </summary>
    Task<List<OccupancyRecord>> ListAllAsync(
        string? spaceId, DateTime from, DateTime to, CancellationToken ct = default);
}
