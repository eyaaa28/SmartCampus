using SmartCampus.Core.DTOs;

namespace SmartCampus.Core.Interfaces;

public interface IReportService
{
    Task<CrowdReportDto> CreateAsync(string userId, CrowdReportRequest request, CancellationToken ct = default);
    Task<List<CrowdReportDto>> ListAsync(ReportFilter filter, CancellationToken ct = default);
    Task<List<CrowdReportDto>> ListMineAsync(string userId, ReportFilter filter, CancellationToken ct = default);
    Task<CrowdReportDto> AcceptAsync(string id, string reviewerId, CancellationToken ct = default);
    Task<CrowdReportDto> RejectAsync(string id, string reviewerId, ReviewRequest request, CancellationToken ct = default);
}
