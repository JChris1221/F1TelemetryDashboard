using F1Telemetry.Core.Interfaces.TelemetryDataManager;
using F1Telemetry.Core.Interfaces.Udp;
using F1Telemetry.Core.Models;
using F1Telemetry.Core.Models.Udp;
using F1Telemetry.Core.Parsers.Udp;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace F1Telemetry.Core.TelemetryData
{
    /// <summary>
    /// This class converts and streams raw udp data to F1 Packets.
    /// </summary>
    public class F1TelemetryDataStream : IF1TelemetryDataStream<F1Packet>
    {
        IUdpListener udpListener;
        IUdpParser<UdpPacket, F1Packet> udpParser;

        public F1TelemetryDataStream(IUdpListener listener, IUdpParser<UdpPacket, F1Packet> updParser)
        {
            udpListener = listener;
            udpParser = updParser;
        }

        public async IAsyncEnumerable<F1Packet> ReadTelemetryPacketsAsync(
    [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var packet in udpListener.ListenAsync(cancellationToken))
            {
                F1Packet parsedPacket = udpParser.Parse(packet);

                if (parsedPacket is CarTelemetryPacket or LapTelemetryPacket)
                {
                    yield return parsedPacket;
                }
            }
        }
    }
}
