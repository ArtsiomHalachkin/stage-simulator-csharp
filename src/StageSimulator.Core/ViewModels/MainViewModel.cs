using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StageSimulator.Core.Calculations;
using StageSimulator.Core.Models;
using StageSimulator.Core.Services;

namespace StageSimulator.Core.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public const double PositionToleranceUm = 0.001;
    public const double MaxTargetUm = 100_000;

    private readonly IStage _stage;

    [ObservableProperty] private double targetX;
    [ObservableProperty] private double targetY;
    [ObservableProperty] private double currentX;
    [ObservableProperty] private double currentY;
    [ObservableProperty] private double distanceToTarget;
    [ObservableProperty] private double estimatedSeconds;
    [ObservableProperty] private bool isAtTarget = true;
    [ObservableProperty] private string status = "Ready";
    [ObservableProperty] private string? errorMessage;

    public MainViewModel(IStage stage)
    {
        _stage = stage;
        _stage.PositionChanged += OnStagePositionChanged;
        SyncFromStage();
    }

    public StageLimits Limits => _stage.Limits;

    partial void OnTargetXChanged(double value)
    {
        if (TryCoerceTarget(value, out double coerced))
        {
            TargetX = coerced;
            return;
        }
        UpdateEstimate();
    }

    partial void OnTargetYChanged(double value)
    {
        if (TryCoerceTarget(value, out double coerced))
        {
            TargetY = coerced;
            return;
        }
        UpdateEstimate();
    }

    private bool TryCoerceTarget(double value, out double coerced)
    {
        coerced = double.IsNaN(value) ? 0 : System.Math.Clamp(value, -MaxTargetUm, MaxTargetUm);
        if (coerced == value)
            return false;

        ErrorMessage = $"Coordinates must be between {-MaxTargetUm:N0} and {MaxTargetUm:N0} µm.";
        return true;
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private async Task MoveAsync(CancellationToken cancellationToken)
    {
        ErrorMessage = null;
        var target = new Position(TargetX, TargetY);

        if (!_stage.Limits.Contains(target))
        {
            ErrorMessage = $"Target {target} is outside the stage limits.";
            return;
        }

        Status = "Moving...";
        try
        {
            await _stage.MoveToAsync(target, cancellationToken);
            Status = "Arrived";
        }
        catch (OperationCanceledException)
        {
            Status = "Stopped";
        }
        catch (Exception ex)
        {
            Status = "Error";
            ErrorMessage = ex.Message;
        }
        finally
        {
            SyncFromStage();
        }
    }

    private void OnStagePositionChanged(object? sender, Position position)
    {
        CurrentX = position.X;
        CurrentY = position.Y;
        UpdateEstimate();
    }

    private void SyncFromStage()
    {
        CurrentX = _stage.CurrentPosition.X;
        CurrentY = _stage.CurrentPosition.Y;
        UpdateEstimate();
    }

    private void UpdateEstimate()
    {
        var current = new Position(CurrentX, CurrentY);
        var target = new Position(TargetX, TargetY);

        DistanceToTarget = StageMath.Distance(current, target);
        EstimatedSeconds = StageMath.TravelTime(DistanceToTarget, _stage.SpeedUmPerSecond).TotalSeconds;
        IsAtTarget = FloatingPoint.NearlyEqual(DistanceToTarget, 0, absoluteTolerance: PositionToleranceUm);
    }
}
