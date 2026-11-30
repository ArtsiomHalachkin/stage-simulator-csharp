using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StageSimulator.Core.Models;
using StageSimulator.Core.Services;
using StageSimulator.Core.ViewModels;

namespace StageSimulator.App;

public partial class App : Application
{
    private ServiceProvider? _services;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var services = new ServiceCollection();

        services.AddOptions<StageOptions>()
            .Bind(configuration.GetSection(StageOptions.SectionName))
            .Validate(options => options.IsValid(), "Invalid stage configuration in appsettings.json.");

        services.AddSingleton(provider =>
        {
            StageOptions options = provider.GetRequiredService<IOptions<StageOptions>>().Value;
            return new StageLimits(options.MinX, options.MaxX, options.MinY, options.MaxY);
        });

        services.AddSingleton<IStage>(provider =>
        {
            StageOptions options = provider.GetRequiredService<IOptions<StageOptions>>().Value;
            return new SimulatedStage(
                provider.GetRequiredService<StageLimits>(),
                options.SpeedUmPerSecond,
                TimeSpan.FromMilliseconds(options.StepDelayMs));
        });

        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();

        _services = services.BuildServiceProvider();

        _services.GetRequiredService<MainWindow>().Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _services?.Dispose();
        base.OnExit(e);
    }
}
