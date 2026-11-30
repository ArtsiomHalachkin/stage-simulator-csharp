using StageSimulator.Core.Models;

namespace StageSimulator.Core.Calculations;

public static class StageMath
{
    public static double Distance(Position from, Position to)
    {
        double dx = to.X - from.X;
        double dy = to.Y - from.Y;
        return System.Math.Sqrt(dx * dx + dy * dy);
    }

    public static TimeSpan TravelTime(double distanceUm, double speedUmPerSecond)
    {
        if (speedUmPerSecond <= 0)
            throw new ArgumentOutOfRangeException(nameof(speedUmPerSecond), "Speed must be positive.");
        if (distanceUm < 0)
            throw new ArgumentOutOfRangeException(nameof(distanceUm), "Distance cannot be negative.");

        return TimeSpan.FromSeconds(distanceUm / speedUmPerSecond);
    }

    public static double Mean(IReadOnlyList<double> values)
    {
        if (values.Count == 0)
            throw new ArgumentException("At least one value is required.", nameof(values));

        double sum = 0;
        foreach (double value in values)
            sum += value;

        return sum / values.Count;
    }

    public static double StandardDeviation(IReadOnlyList<double> values)
    {
        if (values.Count < 2)
            throw new ArgumentException("At least two values are required.", nameof(values));

        double mean = Mean(values);
        double sumOfSquares = 0;
        foreach (double value in values)
            sumOfSquares += (value - mean) * (value - mean);

        return System.Math.Sqrt(sumOfSquares / (values.Count - 1));
    }

    public static double[] MovingAverage(IReadOnlyList<double> values, int window)
    {
        if (window < 1 || window > values.Count)
            throw new ArgumentOutOfRangeException(nameof(window), "Window must be between 1 and the number of values.");

        var result = new double[values.Count - window + 1];
        double windowSum = 0;

        for (int i = 0; i < values.Count; i++)
        {
            windowSum += values[i];
            if (i >= window)
                windowSum -= values[i - window];
            if (i >= window - 1)
                result[i - window + 1] = windowSum / window;
        }

        return result;
    }
}
