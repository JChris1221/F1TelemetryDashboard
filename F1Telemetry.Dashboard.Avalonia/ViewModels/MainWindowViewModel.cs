using Avalonia.Threading;
using F1Telemetry.Core.Interfaces.TelemetryDataManager;
using F1Telemetry.Core.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System;
using CommunityToolkit.Mvvm.ComponentModel;


namespace F1Telemetry.Dashboard.Avalonia.ViewModels
{
    //Temporarily the state of the car
    public partial class MainWindowViewModel : ViewModelBase
    {

        private readonly IF1TelemetryDataStream<F1Packet> _telemetryService;

        private CancellationTokenSource? _cts;
        private Task? _telemetryTask;

        [ObservableProperty]
        private double _throttle;
        [ObservableProperty]
        private double _brake;
        public MainWindowViewModel(IF1TelemetryDataStream<F1Packet> telemetryService)
        {
            _telemetryService = telemetryService;
        }

        public void Start()
        {
            _cts = new CancellationTokenSource();

            _telemetryTask = ReadTelemetryAsync(_cts.Token);
        }

        public async Task StopAsync()
        {
            if (_cts is null)
                return;

            await _cts.CancelAsync();

            if (_telemetryTask is not null)
                await _telemetryTask;

            _cts.Dispose();
            _cts = null;
        }

        private async Task ReadTelemetryAsync(CancellationToken ct)
        {
            await foreach (var packet in
                _telemetryService.ReadTelemetryPacketsAsync(ct))
            {
                switch (packet)
                {
                    case CarTelemetryPacket carTelemetry:
                        var playerIndex = carTelemetry.Header.PlayerCarIndex;

                        if (playerIndex >= carTelemetry.Cars.Length)
                            continue;

                        var playerCar = carTelemetry.Cars[playerIndex];

                        // Update your UI-bound properties here.
                        await Dispatcher.UIThread.InvokeAsync(() =>
                        {
                            Throttle = Math.Round(playerCar.Throttle * 100f);
                            Brake = Math.Round(playerCar.Brake * 100f);
                        });
                        break;

                    case LapTelemetryPacket lapTelemetry:
                        // Process lap information.
                        break;
                }
            }
        }
    }
}
