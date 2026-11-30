using StageSimulator.Core.Calculations;
using StageSimulator.Core.Models;

namespace StageSimulator.Core.Services;

public sealed class SimulatedStage : IStage
{
    private readonly TimeSpan _stepDelay;

    public SimulatedStage(StageLimits limits, double speedUmPerSecond, TimeSpan stepDelay)
    {
        if (speedUmPerSecond <= 0)
            throw new ArgumentOutOfRangeException(nameof(speedUmPerSecond), "Speed must be positive.");
        if (stepDelay < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(stepDelay), "Step delay cannot be negative.");

        Limits = limits;
        SpeedUmPerSecond = speedUmPerSecond;
        _stepDelay = stepDelay;
    }

    public Position CurrentPosition { get; private set; } = Position.Origin;

    public StageLimits Limits { get; }

    public double SpeedUmPerSecond { get; }

    public event EventHandler<Position>? PositionChanged;

    public async Task MoveToAsync(Position target, CancellationToken cancellationToken = default)
    {
        if (!Limits.Contains(target))
            throw new ArgumentOutOfRangeException(nameof(target), $"Target {target} is outside the stage limits.");

        Position start = CurrentPosition;
        double distance = StageMath.Distance(start, target);
        if (FloatingPoint.NearlyEqual(distance, 0))
            return;

        TimeSpan travelTime = StageMath.TravelTime(distance, SpeedUmPerSecond);
        int steps = _stepDelay > TimeSpan.Zero
            ? System.Math.Max(1, (int)System.Math.Ceiling(travelTime / _stepDelay))
            : 1;

        for (int step = 1; step <= steps; step++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            double fraction = (double)step / steps;
            CurrentPosition = new Position(
                start.X + (target.X - start.X) * fraction,
                start.Y + (target.Y - start.Y) * fraction);
            PositionChanged?.Invoke(this, CurrentPosition);

            if (_stepDelay > TimeSpan.Zero)
                await Task.Delay(_stepDelay, cancellationToken);
        }

        CurrentPosition = target;
        PositionChanged?.Invoke(this, CurrentPosition);
    }
}
