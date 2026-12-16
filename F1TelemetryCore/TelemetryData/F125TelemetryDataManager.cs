using F1TelemetryCore.Interfaces.TelemetryDataManager;
using F1TelemetryCore.Interfaces.Udp;
using F1TelemetryCore.Models;
using F1TelemetryCore.Parsers.Udp;

namespace F1TelemetryCore.TelemetryData
{
    /// <summary>
    /// This class is used to manage telemetry data and keeps track of the state of the session
    /// </summary>
    public class F125TelemetryDataManager : ITelemetryDataManager
    {
        ITelemetryRecorder<F125Packet> telemetrySaver;
        ITelemetryLoader<F125Packet> telemetryLoader;
        IUdpListener udpListener;
        F125UdpParser udpParser;

        //State Variables
        private ulong sessionUID;
        private int lapNumber;

        public F125TelemetryDataManager(IUdpListener listener, ITelemetryRecorder<F125Packet> saver, ITelemetryLoader<F125Packet> loader)
        {
            telemetrySaver = saver;
            telemetryLoader = loader;
            udpListener = listener;
            udpParser = new F125UdpParser();
        }

        public async Task StartListenAsync(CancellationToken cancellationToken)
        {
            await foreach (var packet in udpListener.ListenAsync(cancellationToken))
            {
                F125Packet parsedPacket = udpParser.Parse(packet);
                telemetrySaver.Save(parsedPacket, "");
            }
        }
    }

    public class TelemetryLoader : ITelemetryLoader<F125Packet> { 
        public F125Packet Load()
        {
            throw new NotImplementedException();
        }
    }
}
