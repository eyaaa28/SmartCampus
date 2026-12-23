using SmartCampus.Core.Entities;

namespace SmartCampus.Core.Interfaces;

public interface IBuildingRepository
{
    Task<Building?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<List<Building>> ListAsync(bool onlyActive, CancellationToken ct = default);
    Task<Building> CreateAsync(Building building, CancellationToken ct = default);
    Task UpdateAsync(Building building, CancellationToken ct = default);
}
