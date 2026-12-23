using SmartCampus.Core.DTOs;
using SmartCampus.Core.Entities;
using SmartCampus.Core.Exceptions;
using SmartCampus.Core.Interfaces;

namespace SmartCampus.Core.Services;

public class BuildingService(IBuildingRepository buildings) : IBuildingService
{
    public async Task<List<BuildingDto>> ListAsync(bool onlyActive, CancellationToken ct = default)
    {
        var list = await buildings.ListAsync(onlyActive, ct);
        return list.Select(ToDto).ToList();
    }

    public async Task<BuildingDto> GetAsync(string id, CancellationToken ct = default)
    {
        var building = await buildings.GetByIdAsync(id, ct)
            ?? throw new BusinessException(ErrorKind.NotFound, "Bâtiment introuvable.");
        return ToDto(building);
    }

    public async Task<BuildingDto> CreateAsync(BuildingRequest request, CancellationToken ct = default)
    {
        var building = new Building();
        Apply(building, request);
        await buildings.CreateAsync(building, ct);
        return ToDto(building);
    }

    public async Task<BuildingDto> UpdateAsync(string id, BuildingRequest request, CancellationToken ct = default)
    {
        var building = await buildings.GetByIdAsync(id, ct)
            ?? throw new BusinessException(ErrorKind.NotFound, "Bâtiment introuvable.");
        Apply(building, request);
        await buildings.UpdateAsync(building, ct);
        return ToDto(building);
    }

    private static void Apply(Building building, BuildingRequest request)
    {
        building.Name = request.Name.Trim();
        building.Code = request.Code.Trim().ToUpperInvariant();
        building.Location = request.Location.Trim();
        building.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        building.IsActive = request.IsActive;
    }

    private static BuildingDto ToDto(Building b) =>
        new(b.Id, b.Name, b.Code, b.Location, b.Description, b.IsActive);
}
