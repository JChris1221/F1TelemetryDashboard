using System.Net;

namespace F1Telemetry.Core.Models.Udp
{
    public sealed record UdpPacket(
        byte[] Data,
        IPEndPoint RemoteEndPoint,
        DateTimeOffset ReceivedAt
    );
}
