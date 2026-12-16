using F1Telemetry.Core.Interfaces.Udp;
using F1Telemetry.Core.Models.Udp;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

namespace F1Telemetry.Core.Udp
{
    public class UdpListener : IUdpListener
    {
        private readonly int _port;
        private readonly IPAddress _host;

        public UdpListener(IPAddress address, int port)
        {
            _port = port;
            _host = address;
        }

        public async IAsyncEnumerable<UdpPacket> ListenAsync(
        [EnumeratorCancellation]
        CancellationToken cancellationToken = default)
        {
            using var udpClient = new UdpClient(new IPEndPoint(_host, _port));
            while (!cancellationToken.IsCancellationRequested)
            {
                UdpReceiveResult result;

                try
                {
                    result = await udpClient.ReceiveAsync(
                        cancellationToken
                    );
                }

                catch (OperationCanceledException)
                {
                    yield break;
                }

                yield return new UdpPacket(
                    result.Buffer,
                    result.RemoteEndPoint,
                    DateTimeOffset.UtcNow
                );
            }
        }
    }
}
