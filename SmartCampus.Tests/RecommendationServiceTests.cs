using SmartCampus.Core.Entities;
using SmartCampus.Core.Enums;
using SmartCampus.Core.Exceptions;
using SmartCampus.Core.Services;
using SmartCampus.Tests.Fakes;
using Xunit;

namespace SmartCampus.Tests;

public class RecommendationServiceTests
{
    private readonly FakeOccupancyRepository _occupancy = new();
    private readonly FakeSpaceRepository _spaces = new();
    private readonly RecommendationService _service;
    private readonly Space _space;

    public RecommendationServiceTests()
    {
        _service = new RecommendationService(_occupancy, _spaces, TimeZoneInfo.Utc);
        _space = _spaces.Add(new Space { Name = "Bibliothèque", Code = "BIB", Capacity = 100 });
    }

    /// <summary>Dernière date passée (moins de 7 jours) tombant le jour et l'heure demandés.</summary>
    private static DateTime Recent(DayOfWeek day, int hour, int minute = 0)
    {
        var date = DateTime.UtcNow.Date;
        while (date.DayOfWeek != day || date.AddHours(hour) > DateTime.UtcNow)
            date = date.AddDays(-1);

        return date.AddHours(hour).AddMinutes(minute);
    }

    private void AddRecord(DateTime observedAt, double rate)
    {
        _occupancy.Items.Add(new OccupancyRecord
        {
            Id = Ids.New(),
            SpaceId = _space.Id,
            OccupancyRate = rate,
            Level = OccupancyCalculator.LevelFromRate(rate),
            Capacity = 100,
            Source = RecordSource.Manual,
            ObservedAt = observedAt,
            IsValidated = true
        });
    }

    private void AddTypicalWeek()
    {
        // Lundi 9 h : chargé (moyenne 80) ; mardi 14 h : calme (moyenne 20) ; mercredi 10 h : une seule mesure.
        AddRecord(Recent(DayOfWeek.Monday, 9, 0), 80);
        AddRecord(Recent(DayOfWeek.Monday, 9, 10), 90);
        AddRecord(Recent(DayOfWeek.Monday, 9, 20), 70);

        AddRecord(Recent(DayOfWeek.Tuesday, 14, 0), 10);
        AddRecord(Recent(DayOfWeek.Tuesday, 14, 10), 20);
        AddRecord(Recent(DayOfWeek.Tuesday, 14, 20), 30);

        AddRecord(Recent(DayOfWeek.Wednesday, 10, 0), 5);
    }

    [Fact]
    public async Task Recommends_QuietestSlotFirst_AndIgnoresSlotsBelowMinimum()
    {
        AddTypicalWeek();

        var result = await _service.GetAsync(_space.Id, days: 28, minObservations: 3, limit: 5);

        Assert.False(result.InsufficientData);
        Assert.Equal(2, result.BestSlots.Count);

        var best = result.BestSlots[0];
        Assert.Equal(DayOfWeek.Tuesday, best.DayOfWeek);
        Assert.Equal(14, best.StartHour);
        Assert.Equal(15, best.EndHour);
        Assert.Equal(20.0, best.AverageRate);
        Assert.Equal(OccupancyLevel.Low, best.Level);
        Assert.Equal(3, best.Observations);

        var second = result.BestSlots[1];
        Assert.Equal(DayOfWeek.Monday, second.DayOfWeek);
        Assert.Equal(80.0, second.AverageRate);
        Assert.Equal(OccupancyLevel.High, second.Level);

        Assert.DoesNotContain(result.BestSlots, s => s.DayOfWeek == DayOfWeek.Wednesday);
    }

    [Fact]
    public async Task LowerMinimum_IncludesSlotsWithFewObservations()
    {
        AddTypicalWeek();

        var result = await _service.GetAsync(_space.Id, days: 28, minObservations: 1, limit: 5);

        Assert.Equal(3, result.BestSlots.Count);
        Assert.Equal(DayOfWeek.Wednesday, result.BestSlots[0].DayOfWeek);
    }

    [Fact]
    public async Task Limit_KeepsOnlyTheBestSlots()
    {
        AddTypicalWeek();

        var result = await _service.GetAsync(_space.Id, days: 28, minObservations: 1, limit: 1);

        var only = Assert.Single(result.BestSlots);
        Assert.Equal(DayOfWeek.Wednesday, only.DayOfWeek);
    }

    [Fact]
    public async Task NoData_ReportsInsufficientData()
    {
        var result = await _service.GetAsync(_space.Id, days: 28, minObservations: 3, limit: 5);

        Assert.True(result.InsufficientData);
        Assert.Empty(result.BestSlots);
    }

    [Fact]
    public async Task OldMeasures_OutsideThePeriod_AreIgnored()
    {
        for (var i = 0; i < 5; i++)
            AddRecord(DateTime.UtcNow.AddDays(-60).AddMinutes(i), 10);

        var result = await _service.GetAsync(_space.Id, days: 28, minObservations: 1, limit: 5);

        Assert.True(result.InsufficientData);
    }

    [Fact]
    public async Task UnknownSpace_ThrowsNotFound()
    {
        var ex = await Assert.ThrowsAsync<BusinessException>(
            () => _service.GetAsync("inconnu", 28, 3, 5));

        Assert.Equal(ErrorKind.NotFound, ex.Kind);
    }
}
