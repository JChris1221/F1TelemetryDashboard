using F1TelemetryCore.Interfaces.TelemetryDataManager;
using F1TelemetryCore.Interfaces.Udp;
using F1TelemetryCore.Models;
using F1TelemetryCore.Models.Udp;
using F1TelemetryCore.Parsers.Udp;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace F1TelemetryCore.TelemetryData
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
