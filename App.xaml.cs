using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TooltipApp.Core;
using TooltipApp.Services;

namespace TooltipApp;

/// <summary>
/// Application entry point with dependency injection
/// </summary>
public partial class App : System.Windows.Application
{
    private IServiceProvider? _services;
    private PipeServer? _pipeServer;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Configure services
        ConfigureServices();

        // Start pipe server
        _pipeServer = _services!.GetRequiredService<PipeServer>();
        _pipeServer.Start();

        var logger = _services.GetRequiredService<ILogger>();
        logger.LogInformation("TooltipApp started");
    }

    protected override void OnExit(ExitEventArgs e)
    {
        // Cleanup
        _pipeServer?.Stop();

        var windowManager = _services?.GetService<WindowManager>();
        windowManager?.CloseAll();

        var logger = _services?.GetService<ILogger>();
        logger?.LogInformation("TooltipApp exiting");

        base.OnExit(e);
    }

    private void ConfigureServices()
    {
        var services = new ServiceCollection();

        // Logging - use absolute path in executable directory
        var exeDir = AppDomain.CurrentDomain.BaseDirectory;
        var logPath = System.IO.Path.Combine(exeDir, "debug.log");
        services.AddSingleton<ILogger>(new FileLogger(logPath, LogLevel.Debug));

        // Core services
        services.AddSingleton<WindowManager>();
        services.AddSingleton<ThemeManager>();
        services.AddSingleton<CommandProcessor>();
        services.AddSingleton<PipeServer>();

        // Services
        services.AddSingleton<PositionCalculator>();
        services.AddSingleton<AnimationService>();

        _services = services.BuildServiceProvider();
    }

    /// <summary>
    /// Get service from DI container (for MainWindow)
    /// </summary>
    public static T GetService<T>() where T : class
    {
        var app = (App)Current;
        return app._services!.GetRequiredService<T>();
    }
}