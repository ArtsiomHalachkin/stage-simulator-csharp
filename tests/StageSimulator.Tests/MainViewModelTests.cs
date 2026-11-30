using Moq;
using StageSimulator.Core.Models;
using StageSimulator.Core.Services;
using StageSimulator.Core.ViewModels;
using Xunit;

namespace StageSimulator.Tests;

public class MainViewModelTests
{
    private readonly Mock<IStage> _stage = new();
    private Position _stagePosition = Position.Origin;

    public MainViewModelTests()
    {
        _stage.SetupGet(s => s.Limits).Returns(new StageLimits(-1_000, 1_000, -1_000, 1_000));
        _stage.SetupGet(s => s.SpeedUmPerSecond).Returns(100);
        _stage.SetupGet(s => s.CurrentPosition).Returns(() => _stagePosition);

        _stage.Setup(s => s.MoveToAsync(It.IsAny<Position>(), It.IsAny<CancellationToken>()))
              .Callback<Position, CancellationToken>((target, _) => _stagePosition = target)
              .Returns(Task.CompletedTask);
    }

    [Fact]
    public void Constructor_ShowsCurrentStagePosition()
    {
        _stagePosition = new Position(12, 34);

        var vm = new MainViewModel(_stage.Object);

        Assert.Equal(12, vm.CurrentX);
        Assert.Equal(34, vm.CurrentY);
    }

    [Fact]
    public void ChangingTarget_UpdatesDistanceAndEstimate()
    {
        var vm = new MainViewModel(_stage.Object);
        var changed = new List<string?>();
        vm.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        vm.TargetX = 300;
        vm.TargetY = 400;

        Assert.Equal(500, vm.DistanceToTarget, precision: 9);
        Assert.Equal(5, vm.EstimatedSeconds, precision: 9);
        Assert.False(vm.IsAtTarget);
        Assert.Contains(nameof(MainViewModel.DistanceToTarget), changed);
    }

    [Fact]
    public async Task MoveCommand_MovesStageToTarget()
    {
        var vm = new MainViewModel(_stage.Object) { TargetX = 100, TargetY = -50 };

        await vm.MoveCommand.ExecuteAsync(null);

        _stage.Verify(s => s.MoveToAsync(new Position(100, -50), It.IsAny<CancellationToken>()), Times.Once);
        Assert.Equal("Arrived", vm.Status);
        Assert.True(vm.IsAtTarget);
        Assert.Null(vm.ErrorMessage);
    }

    [Fact]
    public async Task MoveCommand_OutsideLimits_DoesNotCallStage()
    {
        var vm = new MainViewModel(_stage.Object) { TargetX = 5_000 };

        await vm.MoveCommand.ExecuteAsync(null);

        _stage.Verify(s => s.MoveToAsync(It.IsAny<Position>(), It.IsAny<CancellationToken>()), Times.Never);
        Assert.NotNull(vm.ErrorMessage);
    }

    [Fact]
    public async Task MoveCommand_WhenStageFails_ShowsError()
    {
        _stage.Setup(s => s.MoveToAsync(It.IsAny<Position>(), It.IsAny<CancellationToken>()))
              .ThrowsAsync(new InvalidOperationException("Vacuum not ready"));
        var vm = new MainViewModel(_stage.Object) { TargetX = 10 };

        await vm.MoveCommand.ExecuteAsync(null);

        Assert.Equal("Error", vm.Status);
        Assert.Equal("Vacuum not ready", vm.ErrorMessage);
    }

    [Fact]
    public async Task CancelCommand_StopsTheMove()
    {
        _stage.Setup(s => s.MoveToAsync(It.IsAny<Position>(), It.IsAny<CancellationToken>()))
              .Returns<Position, CancellationToken>((_, token) => Task.Delay(Timeout.Infinite, token));
        var vm = new MainViewModel(_stage.Object) { TargetX = 10 };

        Task move = vm.MoveCommand.ExecuteAsync(null);
        vm.MoveCancelCommand.Execute(null);
        await move;

        Assert.Equal("Stopped", vm.Status);
    }

    [Fact]
    public void StagePositionChanged_UpdatesCurrentPosition()
    {
        var vm = new MainViewModel(_stage.Object);

        _stage.Raise(s => s.PositionChanged += null, _stage.Object, new Position(5, 6));

        Assert.Equal(5, vm.CurrentX);
        Assert.Equal(6, vm.CurrentY);
    }

    [Theory]
    [InlineData(10_000_000_000d, 100_000d)]
    [InlineData(-10_000_000_000d, -100_000d)]
    [InlineData(double.PositiveInfinity, 100_000d)]
    [InlineData(double.NaN, 0d)]
    public void TargetX_OutOfRange_IsCoercedAndReported(double input, double expected)
    {
        var vm = new MainViewModel(_stage.Object);

        vm.TargetX = input;

        Assert.Equal(expected, vm.TargetX);
        Assert.NotNull(vm.ErrorMessage);
    }

    [Fact]
    public void TargetY_TooLarge_IsCoerced()
    {
        var vm = new MainViewModel(_stage.Object);

        vm.TargetY = 500_000;

        Assert.Equal(MainViewModel.MaxTargetUm, vm.TargetY);
    }

    [Fact]
    public void TargetX_WithinRange_IsKeptWithoutError()
    {
        var vm = new MainViewModel(_stage.Object);

        vm.TargetX = 99_999.5;

        Assert.Equal(99_999.5, vm.TargetX);
        Assert.Null(vm.ErrorMessage);
    }
}
