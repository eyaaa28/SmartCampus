using SmartCampus.Core.DTOs;

namespace SmartCampus.Core.Interfaces;

public interface ISpaceService
{
    Task<List<SpaceDto>> SearchAsync(SpaceFilter filter, CancellationToken ct = default);
    Task<SpaceDto> GetAsync(string id, CancellationToken ct = default);
    Task<SpaceDto> CreateAsync(SpaceRequest request, CancellationToken ct = default);
    Task<SpaceDto> UpdateAsync(string id, SpaceRequest request, CancellationToken ct = default);
}
