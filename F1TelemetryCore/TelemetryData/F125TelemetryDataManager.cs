using F1TelemetryCore.Interfaces.TelemetryDataManager;
using F1TelemetryCore.Interfaces.Udp;
using F1TelemetryCore.Models;
using F1TelemetryCore.Udp;

namespace F1TelemetryCore.TelemetryData
{
    public class F125TelemetryDataManager : ITelemetryDataManager
    {
        ITelemetryRecorder<F125Packet> telemetrySaver;
        ITelemetryLoader<F125Packet> telemetryLoader;
        IUdpListener udpListener;
        F125UdpParser udpParser;

        public F125TelemetryDataManager(IUdpListener listener, ITelemetryRecorder<F125Packet> saver, ITelemetryLoader<F125Packet> loader)
        {
            telemetrySaver = saver;
            telemetryLoader = loader;
            udpListener = listener;
            udpParser = new F125UdpParser();
        }

        public async Task StartRecordAsync(CancellationToken cancellationToken)
        {
            await foreach (var packet in udpListener.ListenAsync(cancellationToken))
            {
                F125Packet parsedPacket = udpParser.Parse(packet);
                telemetrySaver.Save(parsedPacket);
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
