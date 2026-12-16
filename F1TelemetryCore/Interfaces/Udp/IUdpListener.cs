using F1TelemetryCore.Models.Udp;

namespace F1TelemetryCore.Interfaces.Udp
{
    public interface IUdpListener
    {
        public IAsyncEnumerable<UdpPacket> ListenAsync(CancellationToken cancellationToken = default);
    }
}
