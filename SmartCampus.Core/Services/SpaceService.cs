using SmartCampus.Core.DTOs;
using SmartCampus.Core.Entities;
using SmartCampus.Core.Exceptions;
using SmartCampus.Core.Interfaces;

namespace SmartCampus.Core.Services;

public class SpaceService(ISpaceRepository spaces, IBuildingRepository buildings) : ISpaceService
{
    public async Task<List<SpaceDto>> SearchAsync(SpaceFilter filter, CancellationToken ct = default)
    {
        var list = await spaces.SearchAsync(filter, ct);
        return list.Select(ToDto).ToList();
    }

    public async Task<SpaceDto> GetAsync(string id, CancellationToken ct = default)
    {
        var space = await spaces.GetByIdAsync(id, ct)
            ?? throw new BusinessException(ErrorKind.NotFound, "Espace introuvable.");
        return ToDto(space);
    }

    public async Task<SpaceDto> CreateAsync(SpaceRequest request, CancellationToken ct = default)
    {
        await EnsureBuildingExistsAsync(request.BuildingId, ct);

        var space = new Space();
        Apply(space, request);
        await spaces.CreateAsync(space, ct);
        return ToDto(space);
    }

    public async Task<SpaceDto> UpdateAsync(string id, SpaceRequest request, CancellationToken ct = default)
    {
        var space = await spaces.GetByIdAsync(id, ct)
            ?? throw new BusinessException(ErrorKind.NotFound, "Espace introuvable.");

        if (space.BuildingId != request.BuildingId)
            await EnsureBuildingExistsAsync(request.BuildingId, ct);

        Apply(space, request);
        await spaces.UpdateAsync(space, ct);
        return ToDto(space);
    }

    private async Task EnsureBuildingExistsAsync(string buildingId, CancellationToken ct)
    {
        var building = await buildings.GetByIdAsync(buildingId, ct);
        if (building is null || !building.IsActive)
            throw new BusinessException(ErrorKind.Validation, "Le bâtiment indiqué est introuvable ou inactif.");
    }

    private static void Apply(Space space, SpaceRequest request)
    {
        space.BuildingId = request.BuildingId;
        space.Name = request.Name.Trim();
        space.Code = request.Code.Trim().ToUpperInvariant();
        space.Type = request.Type;
        space.Floor = request.Floor;
        space.Capacity = request.Capacity;
        space.Equipment = request.Equipment
            .Select(e => e.Trim())
            .Where(e => e.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        space.Status = request.Status;
    }

    private static SpaceDto ToDto(Space s) =>
        new(s.Id, s.BuildingId, s.Name, s.Code, s.Type, s.Floor, s.Capacity, s.Equipment, s.Status);
}
