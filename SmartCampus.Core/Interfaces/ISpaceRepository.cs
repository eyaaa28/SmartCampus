using SmartCampus.Core.DTOs;
using SmartCampus.Core.Entities;

namespace SmartCampus.Core.Interfaces;

public interface ISpaceRepository
{
    Task<Space?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<List<Space>> SearchAsync(SpaceFilter filter, CancellationToken ct = default);
    Task<Space> CreateAsync(Space space, CancellationToken ct = default);
    Task UpdateAsync(Space space, CancellationToken ct = default);
}
