using Avalonia.Controls;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using F1Telemetry.Core.Interfaces.TelemetryData;
using F1Telemetry.Core.Models;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Media;


namespace F1Telemetry.Dashboard.Avalonia.ViewModels
{
    //class needs revision.
    public partial class MainWindowViewModel : ViewModelBase
    {

        private readonly IF1TelemetryOrchestrator _telemetryService;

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
        [ObservableProperty]
        private int _speedInKPH;
        [ObservableProperty]
        private float _rpm;
        public ObservableCollection<double> ThrottleInputHistory { get; set; } = [];
        public ObservableCollection<double> BrakeInputHistory { get; set; } = [];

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

        public MainWindowViewModel(IF1TelemetryOrchestrator telemetryService)
        {
            _telemetryService = telemetryService;
        }

        public void Start()
        {
            _cts = new CancellationTokenSource();

            _telemetryTask = UpdateUIAsync(_cts.Token);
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


        //revise this function to only update the UI based on a car state class.
        //An orchestrator class will handle updating the car state.
        //The only job of this function should be to only reflect those car state changes in the UI.
        private async Task UpdateUIAsync(CancellationToken ct)
        {
            _telemetryService.StartAsync(ct);
        }

        //private void OnCarsUpdated()
        //{
        //    await foreach (var packet in
        //       _telemetryService.StartAsync(ct))
        //    {
        //        SessionTime = packet.header.SessionTime;
        //        switch (packet)
        //        {
        //            case CarTelemetryPacket carTelemetry:
        //                var playerIndex = carTelemetry.Header.PlayerCarIndex;

        //                if (playerIndex >= carTelemetry.Cars.Length)
        //                    continue;

        //                var playerCar = carTelemetry.Cars[playerIndex];

        //                await Dispatcher.UIThread.InvokeAsync(() =>
        //                {
        //                    double throttlePercent = Math.Round(playerCar.Throttle * 100f);
        //                    double brakePercent = Math.Round(playerCar.Brake * 100f);

        //                    SpeedInKPH = (int)playerCar.Speed;
        //                    Rpm = (int)playerCar.EngineRPM;

        //                    Throttle = (int)throttlePercent;
        //                    ThrottleInputHistory.Add(throttlePercent);



        //                    Brake = (int)brakePercent;
        //                    BrakeInputHistory.Add(brakePercent);

        //                });
        //                break;

        //            case LapTelemetryPacket lapTelemetry:
        //                // Process lap information.
        //                int currentLapNumber = (int)lapTelemetry.Cars[lapTelemetry.header.PlayerCarIndex].CurrentLapNum;
        //                int currentLapDistance = (int)lapTelemetry.Cars[lapTelemetry.header.PlayerCarIndex].LapDistance;
        //                if (IsNewLap(currentLapNumber, currentLapDistance))
        //                {
        //                    lapNumber = currentLapNumber;

        //                    BrakeInputHistory.Clear();
        //                    ThrottleInputHistory.Clear();
        //                }
        //                lapDistance = currentLapDistance;
        //                break;
        //        }
        //    }
        //}
    }
}
