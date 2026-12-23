using SmartCampus.Core.Enums;

namespace SmartCampus.Core.DTOs;

public class SpaceFilter
{
    public string? BuildingId { get; set; }
    public SpaceType? Type { get; set; }
    public SpaceStatus? Status { get; set; }
    public int? Floor { get; set; }
    public int? MinCapacity { get; set; }
    public string? Text { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}
