using StageSimulator.Core.Models;
using StageSimulator.Core.Services;
using Xunit;

namespace StageSimulator.Tests;

public class SimulatedStageTests
{
    private static readonly StageLimits Limits = new(-1_000, 1_000, -1_000, 1_000);

    private static SimulatedStage CreateStage() =>
        new(Limits, speedUmPerSecond: 500, stepDelay: TimeSpan.Zero);

    [Fact]
    public async Task MoveToAsync_ReachesTargetExactly()
    {
        var stage = CreateStage();
        var target = new Position(100.5, -200.25);

        await stage.MoveToAsync(target);

        Assert.Equal(target, stage.CurrentPosition);
    }

    [Fact]
    public async Task MoveToAsync_RaisesPositionChanged()
    {
        var stage = CreateStage();
        var reported = new List<Position>();
        stage.PositionChanged += (_, position) => reported.Add(position);

        await stage.MoveToAsync(new Position(10, 10));

        Assert.NotEmpty(reported);
        Assert.Equal(new Position(10, 10), reported[^1]);
    }

    [Fact]
    public async Task MoveToAsync_OutsideLimits_ThrowsAndDoesNotMove()
    {
        var stage = CreateStage();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => stage.MoveToAsync(new Position(5_000, 0)));

        Assert.Equal(Position.Origin, stage.CurrentPosition);
    }

    [Fact]
    public async Task MoveToAsync_WhenCancelled_ThrowsOperationCanceled()
    {
        var stage = CreateStage();
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => stage.MoveToAsync(new Position(100, 100), cts.Token));
    }

    [Fact]
    public void Constructor_RejectsZeroSpeed()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new SimulatedStage(Limits, speedUmPerSecond: 0, stepDelay: TimeSpan.Zero));
    }
}
