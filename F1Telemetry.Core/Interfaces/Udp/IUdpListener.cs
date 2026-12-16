using F1Telemetry.Core.Models.Udp;

namespace F1Telemetry.Core.Interfaces.Udp
{
    public interface IUdpListener
    {
        public IAsyncEnumerable<UdpPacket> ListenAsync(CancellationToken cancellationToken = default);
    }
}
