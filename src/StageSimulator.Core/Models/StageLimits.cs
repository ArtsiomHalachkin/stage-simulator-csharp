namespace StageSimulator.Core.Models;

public sealed record StageLimits(double MinX, double MaxX, double MinY, double MaxY)
{
    public bool Contains(Position position) =>
        position.X >= MinX && position.X <= MaxX &&
        position.Y >= MinY && position.Y <= MaxY;
}
