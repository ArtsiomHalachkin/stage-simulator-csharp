using StageSimulator.Core.Calculations;
using StageSimulator.Core.Models;
using Xunit;

namespace StageSimulator.Tests;

public class StageMathTests
{
    [Fact]
    public void Distance_UsesPythagoras()
    {
        double distance = StageMath.Distance(new Position(0, 0), new Position(3, 4));

        Assert.True(FloatingPoint.NearlyEqual(5.0, distance));
    }

    [Fact]
    public void TravelTime_IsDistanceDividedBySpeed()
    {
        TimeSpan time = StageMath.TravelTime(distanceUm: 5_000, speedUmPerSecond: 2_000);

        Assert.True(FloatingPoint.NearlyEqual(2.5, time.TotalSeconds));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void TravelTime_RejectsNonPositiveSpeed(double speed)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => StageMath.TravelTime(100, speed));
    }

    [Fact]
    public void Mean_DoesNotTruncate()
    {
        double mean = StageMath.Mean(new[] { 7.0, 8.0 });

        Assert.True(FloatingPoint.NearlyEqual(7.5, mean));
    }

    [Fact]
    public void StandardDeviation_MatchesKnownValue()
    {
        double[] values = { 2, 4, 4, 4, 5, 5, 7, 9 };

        double std = StageMath.StandardDeviation(values);

        Assert.True(FloatingPoint.NearlyEqual(System.Math.Sqrt(32.0 / 7.0), std));
    }

    [Fact]
    public void MovingAverage_SmoothsTheSeries()
    {
        double[] result = StageMath.MovingAverage(new[] { 1.0, 2.0, 3.0, 4.0, 5.0 }, window: 3);

        Assert.Equal(3, result.Length);
        Assert.True(FloatingPoint.NearlyEqual(2.0, result[0]));
        Assert.True(FloatingPoint.NearlyEqual(3.0, result[1]));
        Assert.True(FloatingPoint.NearlyEqual(4.0, result[2]));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void MovingAverage_RejectsInvalidWindow(int window)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => StageMath.MovingAverage(new[] { 1.0, 2.0, 3.0, 4.0, 5.0 }, window));
    }
}
