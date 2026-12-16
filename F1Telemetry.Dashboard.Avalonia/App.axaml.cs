using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using F1Telemetry.Core.Interfaces.TelemetryDataManager;
using F1Telemetry.Core.Interfaces.Udp;
using F1Telemetry.Core.Models;
using F1Telemetry.Core.Models.Udp;
using F1Telemetry.Core.Parsers.Udp;
using F1Telemetry.Core.TelemetryData;
using F1Telemetry.Core.Udp;
using F1Telemetry.Dashboard.Avalonia.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace F1Telemetry.Dashboard;

public partial class App : Application
{
    private ServiceProvider? _services;
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var services = new ServiceCollection();

        //Infrastructure
        services.AddSingleton<IUdpListener>(_ => new UdpListener(IPAddress.Parse("127.0.0.1"), 22027));
        services.AddSingleton<IUdpParser<UdpPacket, F1Packet>, F125UdpParser>();

        //Telemetry
        services.AddSingleton<IF1TelemetryDataStream<F1Packet>, F1TelemetryDataStream>();

        // UI
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<MainWindow>();

        _services = services.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var mainWindow = _services.GetRequiredService<MainWindow>();
            var viewModel = _services.GetRequiredService<MainWindowViewModel>();

            mainWindow.Initialize(viewModel);

            desktop.MainWindow = mainWindow;

            desktop.Exit += (_, _) => _services.Dispose();
        }

        base.OnFrameworkInitializationCompleted();
    }
}