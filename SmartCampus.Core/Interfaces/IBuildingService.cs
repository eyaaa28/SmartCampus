using SmartCampus.Core.DTOs;

namespace SmartCampus.Core.Interfaces;

public interface IBuildingService
{
    Task<List<BuildingDto>> ListAsync(bool onlyActive, CancellationToken ct = default);
    Task<BuildingDto> GetAsync(string id, CancellationToken ct = default);
    Task<BuildingDto> CreateAsync(BuildingRequest request, CancellationToken ct = default);
    Task<BuildingDto> UpdateAsync(string id, BuildingRequest request, CancellationToken ct = default);
}
