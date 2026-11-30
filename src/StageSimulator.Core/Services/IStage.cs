using StageSimulator.Core.Models;

namespace StageSimulator.Core.Services;

public interface IStage
{
    Position CurrentPosition { get; }

    StageLimits Limits { get; }

    double SpeedUmPerSecond { get; }

    event EventHandler<Position>? PositionChanged;

    Task MoveToAsync(Position target, CancellationToken cancellationToken = default);
}
