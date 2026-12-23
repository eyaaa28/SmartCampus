using SmartCampus.Core.DTOs;
using SmartCampus.Core.Entities;
using SmartCampus.Core.Enums;
using SmartCampus.Core.Exceptions;
using SmartCampus.Core.Services;
using SmartCampus.Tests.Fakes;
using Xunit;

namespace SmartCampus.Tests;

public class ReportServiceTests
{
    private readonly FakeUserRepository _users = new();
    private readonly FakeSpaceRepository _spaces = new();
    private readonly FakeCrowdReportRepository _reports = new();
    private readonly FakeOccupancyRepository _occupancy = new();
    private readonly FakeAuditLogRepository _audit = new();
    private readonly ReportService _service;

    private readonly User _student;
    private readonly Space _space;
    private readonly string _reviewerId = Ids.New();

    public ReportServiceTests()
    {
        _service = new ReportService(_reports, _spaces, _users, _occupancy, _audit);

        _student = _users.Add(new User
        {
            FullName = "Etudiant Test",
            Email = "test@example.com",
            Role = Role.Student
        });

        _space = _spaces.Add(new Space
        {
            Name = "Salle A101",
            Code = "A101",
            BuildingId = Ids.New(),
            Capacity = 40,
            Status = SpaceStatus.Open
        });
    }

    private CrowdReportRequest Request(OccupancyLevel level, int? count = null) => new()
    {
        SpaceId = _space.Id,
        ReportedLevel = level,
        ReportedCount = count
    };

    private static async Task AssertKindAsync(ErrorKind kind, Func<Task> action)
    {
        var ex = await Assert.ThrowsAsync<BusinessException>(action);
        Assert.Equal(kind, ex.Kind);
    }

    // ---------- Création d'un signalement ----------

    [Fact]
    public async Task Create_ValidReport_IsPending()
    {
        var dto = await _service.CreateAsync(_student.Id, Request(OccupancyLevel.High, 35));

        Assert.Equal(ReportStatus.Pending, dto.Status);
        Assert.Equal(_student.Id, dto.UserId);
        Assert.Single(_reports.Items);
    }

    [Fact]
    public async Task Create_UnknownLevel_ThrowsValidation()
    {
        await AssertKindAsync(ErrorKind.Validation,
            () => _service.CreateAsync(_student.Id, Request(OccupancyLevel.Unknown)));
    }

    [Fact]
    public async Task Create_ClosedSpace_ThrowsConflict()
    {
        _space.Status = SpaceStatus.TemporarilyClosed;

        await AssertKindAsync(ErrorKind.Conflict,
            () => _service.CreateAsync(_student.Id, Request(OccupancyLevel.High)));
    }

    [Fact]
    public async Task Create_CountAboveCapacity_ThrowsValidation()
    {
        await AssertKindAsync(ErrorKind.Validation,
            () => _service.CreateAsync(_student.Id, Request(OccupancyLevel.Full, 41)));
    }

    [Fact]
    public async Task Create_SecondPendingReportForSameSpace_ThrowsConflict()
    {
        await _service.CreateAsync(_student.Id, Request(OccupancyLevel.High));

        await AssertKindAsync(ErrorKind.Conflict,
            () => _service.CreateAsync(_student.Id, Request(OccupancyLevel.Low)));
    }

    [Fact]
    public async Task Create_InactiveUser_ThrowsForbidden()
    {
        _student.IsActive = false;

        await AssertKindAsync(ErrorKind.Forbidden,
            () => _service.CreateAsync(_student.Id, Request(OccupancyLevel.High)));
    }

    [Fact]
    public async Task Create_UnknownSpace_ThrowsNotFound()
    {
        var request = Request(OccupancyLevel.High);
        request.SpaceId = "espace-inconnu";

        await AssertKindAsync(ErrorKind.NotFound, () => _service.CreateAsync(_student.Id, request));
    }

    // ---------- Acceptation ----------

    [Fact]
    public async Task Accept_WithCount_CreatesRecordWithComputedRate()
    {
        var report = await _service.CreateAsync(_student.Id, Request(OccupancyLevel.High, 35));

        var accepted = await _service.AcceptAsync(report.Id, _reviewerId);

        Assert.Equal(ReportStatus.Accepted, accepted.Status);

        var record = Assert.Single(_occupancy.Items);
        Assert.Equal(87.5, record.OccupancyRate);
        Assert.Equal(OccupancyLevel.High, record.Level);
        Assert.Equal(RecordSource.ValidatedReport, record.Source);
        Assert.Equal(report.Id, record.ReportId);
        Assert.True(record.IsValidated);
        Assert.Equal(40, record.Capacity);

        Assert.Contains(_audit.Items, a => a.Action == "report.accepted" && a.EntityId == report.Id);
    }

    [Fact]
    public async Task Accept_WithoutCount_UsesRepresentativeRateOfTheLevel()
    {
        var report = await _service.CreateAsync(_student.Id, Request(OccupancyLevel.Low));

        await _service.AcceptAsync(report.Id, _reviewerId);

        var record = Assert.Single(_occupancy.Items);
        Assert.Equal(20.0, record.OccupancyRate);
        Assert.Equal(OccupancyLevel.Low, record.Level);
        Assert.Null(record.OccupancyCount);
    }

    [Fact]
    public async Task Accept_Twice_ThrowsConflictAndCreatesOnlyOneRecord()
    {
        var report = await _service.CreateAsync(_student.Id, Request(OccupancyLevel.High, 35));
        await _service.AcceptAsync(report.Id, _reviewerId);

        await AssertKindAsync(ErrorKind.Conflict, () => _service.AcceptAsync(report.Id, _reviewerId));
        Assert.Single(_occupancy.Items);
    }

    [Fact]
    public async Task Accept_UnknownReport_ThrowsNotFound()
    {
        await AssertKindAsync(ErrorKind.NotFound, () => _service.AcceptAsync("inconnu", _reviewerId));
    }

    // ---------- Rejet ----------

    [Fact]
    public async Task Reject_WithoutNote_ThrowsValidationAndKeepsReportPending()
    {
        var report = await _service.CreateAsync(_student.Id, Request(OccupancyLevel.High));

        await AssertKindAsync(ErrorKind.Validation,
            () => _service.RejectAsync(report.Id, _reviewerId, new ReviewRequest { Note = "   " }));

        Assert.Equal(ReportStatus.Pending, _reports.Items[0].Status);
    }

    [Fact]
    public async Task Reject_WithNote_SetsStatusWritesAuditAndCreatesNoRecord()
    {
        var report = await _service.CreateAsync(_student.Id, Request(OccupancyLevel.High));

        var rejected = await _service.RejectAsync(
            report.Id, _reviewerId, new ReviewRequest { Note = "Incohérent" });

        Assert.Equal(ReportStatus.Rejected, rejected.Status);
        Assert.Equal("Incohérent", rejected.ReviewNote);
        Assert.Empty(_occupancy.Items);
        Assert.Contains(_audit.Items, a => a.Action == "report.rejected");
    }

    [Fact]
    public async Task Reject_AfterAcceptance_ThrowsConflict()
    {
        var report = await _service.CreateAsync(_student.Id, Request(OccupancyLevel.High));
        await _service.AcceptAsync(report.Id, _reviewerId);

        await AssertKindAsync(ErrorKind.Conflict,
            () => _service.RejectAsync(report.Id, _reviewerId, new ReviewRequest { Note = "Trop tard" }));
    }
}
