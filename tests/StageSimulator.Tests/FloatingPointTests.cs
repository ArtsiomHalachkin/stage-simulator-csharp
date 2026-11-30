using StageSimulator.Core.Calculations;
using Xunit;

namespace StageSimulator.Tests;

public class FloatingPointTests
{
    [Fact]
    public void EqualsOperator_FailsForPointOnePlusPointTwo()
    {
        double sum = 0.1 + 0.2;
        double expected = 0.3;

        Assert.False(sum == expected);
    }

    [Fact]
    public void NearlyEqual_TreatsPointOnePlusPointTwoAsPointThree()
    {
        double sum = 0.1 + 0.2;

        Assert.True(FloatingPoint.NearlyEqual(sum, 0.3));
    }

    [Fact]
    public void RelativeTolerance_WorksForLargeValues()
    {
        double a = 1e12;
        double b = 1e12 + 0.001;

        Assert.False(System.Math.Abs(a - b) < 1e-9);
        Assert.True(FloatingPoint.NearlyEqual(a, b));
    }

    [Theory]
    [InlineData(1.0, 1.1)]
    [InlineData(0.0, 1e-6)]
    [InlineData(-5.0, 5.0)]
    public void NearlyEqual_ReturnsFalse_ForClearlyDifferentValues(double a, double b)
    {
        Assert.False(FloatingPoint.NearlyEqual(a, b));
    }

    [Fact]
    public void NearlyEqual_IsSymmetric()
    {
        Assert.Equal(
            FloatingPoint.NearlyEqual(0.3, 0.1 + 0.2),
            FloatingPoint.NearlyEqual(0.1 + 0.2, 0.3));
    }

    [Fact]
    public void NaN_IsNeverEqual()
    {
        Assert.False(FloatingPoint.NearlyEqual(double.NaN, double.NaN));
    }

    [Fact]
    public void Infinity_HandledCorrectly()
    {
        Assert.True(FloatingPoint.NearlyEqual(double.PositiveInfinity, double.PositiveInfinity));
        Assert.False(FloatingPoint.NearlyEqual(double.PositiveInfinity, 1e300));
    }
}
