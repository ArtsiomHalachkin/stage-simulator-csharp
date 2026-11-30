namespace StageSimulator.Core.Models;

public readonly record struct Position(double X, double Y)
{
    public static Position Origin => new(0, 0);

    public override string ToString() => $"({X:F2} µm, {Y:F2} µm)";
}
