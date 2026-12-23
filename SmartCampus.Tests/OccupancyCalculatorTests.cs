using SmartCampus.Core.Enums;
using SmartCampus.Core.Services;
using Xunit;

namespace SmartCampus.Tests;

public class OccupancyCalculatorTests
{
    [Theory]
    [InlineData(0.0, OccupancyLevel.Low)]
    [InlineData(34.9, OccupancyLevel.Low)]
    [InlineData(35.0, OccupancyLevel.Moderate)]
    [InlineData(64.9, OccupancyLevel.Moderate)]
    [InlineData(65.0, OccupancyLevel.High)]
    [InlineData(89.9, OccupancyLevel.High)]
    [InlineData(90.0, OccupancyLevel.Full)]
    [InlineData(100.0, OccupancyLevel.Full)]
    public void LevelFromRate_UsesThresholds(double rate, OccupancyLevel expected)
    {
        Assert.Equal(expected, OccupancyCalculator.LevelFromRate(rate));
    }

    [Theory]
    [InlineData(OccupancyLevel.Low, 20.0)]
    [InlineData(OccupancyLevel.Moderate, 50.0)]
    [InlineData(OccupancyLevel.High, 80.0)]
    [InlineData(OccupancyLevel.Full, 100.0)]
    public void RateFromLevel_ReturnsRepresentativeRate(OccupancyLevel level, double expected)
    {
        Assert.Equal(expected, OccupancyCalculator.RateFromLevel(level));
    }

    [Theory]
    [InlineData(OccupancyLevel.Low)]
    [InlineData(OccupancyLevel.Moderate)]
    [InlineData(OccupancyLevel.High)]
    [InlineData(OccupancyLevel.Full)]
    public void RepresentativeRate_BelongsToItsOwnLevel(OccupancyLevel level)
    {
        var rate = OccupancyCalculator.RateFromLevel(level);
        Assert.Equal(level, OccupancyCalculator.LevelFromRate(rate));
    }

    [Fact]
    public void RateFromLevel_UnknownLevel_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => OccupancyCalculator.RateFromLevel(OccupancyLevel.Unknown));
    }

    [Fact]
    public void FromCount_ComputesRateAndLevel()
    {
        var (rate, level) = OccupancyCalculator.FromCount(35, 40);

        Assert.Equal(87.5, rate);
        Assert.Equal(OccupancyLevel.High, level);
    }

    [Fact]
    public void FromCount_SmallCount_IsLow()
    {
        var (rate, level) = OccupancyCalculator.FromCount(12, 40);

        Assert.Equal(30.0, rate);
        Assert.Equal(OccupancyLevel.Low, level);
    }

    [Fact]
    public void FromCount_AboveCapacity_IsCappedAt100()
    {
        var (rate, level) = OccupancyCalculator.FromCount(50, 40);

        Assert.Equal(100.0, rate);
        Assert.Equal(OccupancyLevel.Full, level);
    }

    [Fact]
    public void FromCount_Zero_IsLow()
    {
        var (rate, level) = OccupancyCalculator.FromCount(0, 40);

        Assert.Equal(0.0, rate);
        Assert.Equal(OccupancyLevel.Low, level);
    }
}
