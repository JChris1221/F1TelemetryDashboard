using F1Telemetry.Core.Interfaces.TelemetryData;
using F1Telemetry.Core.Interfaces.Udp;
using F1Telemetry.Core.Models;
using F1Telemetry.Core.Udp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace F1Telemetry.Core.TelemetryData
{
    /// <summary>
    /// Consumer of F1TelemetryDataStream and the orchestrator of all 22 car states
    /// </summary>
    public class F1TelemetryOrchestrator
    {
        public int PlayerCarIndex { get { return _playerCarIndex; } }
        public List<F1CarState> Cars { get { return _cars; } }

        private List<F1CarState> _cars;
        private IF1TelemetryDataStream<F1Packet> _dataStreamer;
        private int _playerCarIndex;
        public F1TelemetryOrchestrator(IF1TelemetryDataStream<F1Packet> dataStreamer, int carCount)
        {
            _dataStreamer = dataStreamer;
            _cars = new List<F1CarState>();
            for (int x = 0; x < carCount; x++) {
                _cars.Add(new F1CarState(0, x, ""));
                //_cars.OrderBy((x) => x.Index);
            }
        }

        public async void StartAsync(
   [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (F1Packet packet in _dataStreamer.ReadTelemetryPacketsAsync(cancellationToken))
            {
                for (int x = 0; x < _cars.Count; x++)
                {
                    _cars[x].UpdateState(packet);
                }
                _playerCarIndex = packet.header.PlayerCarIndex;
            }
        }
    }
}
