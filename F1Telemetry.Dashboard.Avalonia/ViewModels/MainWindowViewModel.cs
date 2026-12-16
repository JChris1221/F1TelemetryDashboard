using Avalonia.Controls;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using F1Telemetry.Core.Interfaces.TelemetryDataManager;
using F1Telemetry.Core.Models;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Media;


namespace F1Telemetry.Dashboard.Avalonia.ViewModels
{
    //Temporarily the state of the car
    public partial class MainWindowViewModel : ViewModelBase
    {

        private readonly IF1TelemetryDataStream<F1Packet> _telemetryService;

        private CancellationTokenSource? _cts;
        private Task? _telemetryTask;

        public readonly Color GreenColor = Color.Parse("#32a852");
        public readonly Color RedColor = Color.Parse("#F44336");

        [ObservableProperty]
        private double _throttle;
        [ObservableProperty]
        private double _brake;
        [ObservableProperty]
        private float _sessionTime;

        public ObservableCollection<double> ThrottleInputHistory { get; set; } = [];
        public ObservableCollection<double> BrakeInputHistory { get; set; } = [];
        public ObservableCollection<int> BrakeInput { get; set; } = [0];
        public ObservableCollection<int> ThrottleInput { get; set; } = [0];

        public Func<DateTime, string> LabelsFormatter { get; } = Formatter;

        public Axis[] YAxes { get; set; } =
        [
            new Axis
            {
                MinLimit = 0,
                MaxLimit = 100,
                MinStep = 5
            }
        ];

        public string[] InputLabels { get; set; } = { "Brake & Throttle" };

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
                SessionTime = packet.header.SessionTime;
                switch (packet)
                {
                    case CarTelemetryPacket carTelemetry:
                        var playerIndex = carTelemetry.Header.PlayerCarIndex;

                        if (playerIndex >= carTelemetry.Cars.Length)
                            continue;

                        var playerCar = carTelemetry.Cars[playerIndex];

                        await Dispatcher.UIThread.InvokeAsync(() =>
                        {
                            double throttlePercent = Math.Round(playerCar.Throttle * 100f);
                            double brakePercent = Math.Round(playerCar.Brake * 100f);

                            ThrottleInput[0] = (int)throttlePercent;
                            ThrottleInputHistory.Add(throttlePercent);
                            if (ThrottleInputHistory.Count > 200)
                                ThrottleInputHistory.RemoveAt(0);

                            BrakeInput[0] = (int)brakePercent;
                            BrakeInputHistory.Add(brakePercent);
                            if (BrakeInputHistory.Count > 200)
                                BrakeInputHistory.RemoveAt(0);

                           
                        });
                        break;

                    case LapTelemetryPacket lapTelemetry:
                        // Process lap information.
                        break;
                }
            }
        }
        private static string Formatter(DateTime date)
        {
            var secsAgo = (DateTime.Now - date).TotalSeconds;

            return secsAgo < 1
                ? "now"
                : $"{secsAgo:N0}s ago";
        }
    }
}
