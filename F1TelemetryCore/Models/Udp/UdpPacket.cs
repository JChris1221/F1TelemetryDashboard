using System.Net;

namespace F1TelemetryCore.Models.Udp
{
    public sealed record UdpPacket(
        byte[] Data,
        IPEndPoint RemoteEndPoint,
        DateTimeOffset ReceivedAt
    );
}
