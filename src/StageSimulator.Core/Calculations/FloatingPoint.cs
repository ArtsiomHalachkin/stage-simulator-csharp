namespace StageSimulator.Core.Calculations;

public static class FloatingPoint
{
    public const double DefaultAbsoluteTolerance = 1e-9;
    public const double DefaultRelativeTolerance = 1e-9;

    public static bool NearlyEqual(
        double a,
        double b,
        double absoluteTolerance = DefaultAbsoluteTolerance,
        double relativeTolerance = DefaultRelativeTolerance)
    {
        if (double.IsNaN(a) || double.IsNaN(b))
            return false;

        if (a == b)
            return true;

        if (double.IsInfinity(a) || double.IsInfinity(b))
            return false;

        double difference = System.Math.Abs(a - b);
        if (difference <= absoluteTolerance)
            return true;

        double largest = System.Math.Max(System.Math.Abs(a), System.Math.Abs(b));
        return difference <= relativeTolerance * largest;
    }
}
