# Stage Simulator

A small WPF application that simulates the motorised stage of a microscope.
It is a learning project that shows the fundamentals of a .NET desktop application:
**MVVM, dependency injection, async/await with cancellation, unit tests with mocks,
and safe floating-point comparison.**

## Features

- Move the stage to a target X/Y position (µm) with a **Stop** button (`CancellationToken`).
- Live position updates while the stage is moving.
- Calculations: distance to target, estimated travel time, "at target" check with a 1 nm tolerance.
- Stage limits validation and error reporting.

## Architecture

```
StageSimulator.App (WPF, View)
   └── binds to ──► MainViewModel (Core)
                       └── depends on ──► IStage (interface)
                                             └── SimulatedStage (or real hardware driver)
```

| Project | Contents |
| --- | --- |
| `StageSimulator.Core` | Models, calculations, `IStage` + `SimulatedStage`, `MainViewModel`. No WPF dependency. |
| `StageSimulator.App` | WPF views and the DI composition root (`App.xaml.cs`). |
| `StageSimulator.Tests` | xUnit tests with Moq. Run on any OS. |

### Key decisions

- **MVVM:** the View only binds to the ViewModel (`{Binding TargetX}`, `Command="{Binding MoveCommand}"`).
  The ViewModel has no reference to WPF, so it is unit-testable.
  [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/) generates
  `INotifyPropertyChanged` properties (`[ObservableProperty]`) and commands (`[RelayCommand]`).
- **Dependency injection:** `MainViewModel` receives `IStage` through its constructor.
  `App.xaml.cs` is the only place that decides to use `SimulatedStage`; swapping in a real hardware
  driver would not change the ViewModel.
- **Async + cancellation:** moves are `async`, the UI stays responsive, and **Stop** cancels the move
  via `CancellationToken`.
- **Floating point:** values are never compared with `==`. `FloatingPoint.NearlyEqual` combines an
  absolute tolerance (for values near zero) with a relative tolerance (for large values) and handles
  `NaN` and infinity.

## Running

Requirements: .NET 8 SDK; Windows for the WPF app.

```bash
dotnet run --project src/StageSimulator.App     # start the app (Windows)
dotnet test                                       # run all tests
dotnet test tests/StageSimulator.Tests            # tests only (any OS)
```

## Tests

- `FloatingPointTests`: `0.1 + 0.2 != 0.3`, absolute vs. relative tolerance, `NaN`, infinity.
- `StageMathTests`: distance, travel time, mean, standard deviation, moving average.
- `SimulatedStageTests`: reaching the target, events, limits, cancellation.
- `MainViewModelTests`: the ViewModel with a mocked `IStage` (Moq), including errors and cancellation.
