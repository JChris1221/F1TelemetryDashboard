using F1TelemetryCore.Enums;
using F1TelemetryCore.Interfaces.Udp;
using F1TelemetryCore.Models;
using F1TelemetryCore.Models.Udp;
using System.Buffers.Binary;
using System.Diagnostics;


namespace F1TelemetryCore.Udp
{
    public class F125UdpParser : IUdpParser<UdpPacket, F125Packet>
    {
        private const int HeaderSize = 29;

        public F125Packet Parse(UdpPacket udpPacket)
        {
            F125Packet parsedPacket = new F125Packet();
            ArgumentNullException.ThrowIfNull(udpPacket);

            ReadOnlySpan<byte> data = udpPacket.Data;

            if (data.Length < HeaderSize)
                throw new ArgumentException("Invalid F1 packet: header is incomplete.");

            parsedPacket.header.PacketFormat = BinaryPrimitives.ReadUInt16LittleEndian(data[0..2]);

            parsedPacket.header.GameYear = data[2];
            parsedPacket.header.GameMajorVersion = data[3];
            parsedPacket.header.GameMinorVersion = data[4];
            parsedPacket.header.PacketId = data[6];
            //Header packet up until index 28 of byte[]

            F1PacketType type = GetPacketType(parsedPacket.header);

            if (GetPacketType(parsedPacket.header) == F1PacketType.CarTelemetry)
            {
                ReadOnlySpan<byte> bytes = data;
                Debug.WriteLine("Car Telemetry");
            }

            return parsedPacket;
        }

        public F1PacketType GetPacketType(F125PacketHeader header)
        {
            if (!Enum.IsDefined(typeof(F1PacketType), header.PacketId))
                throw new NotSupportedException(
                    $"Unknown F1 packet ID: {header.PacketId}");

            return (F1PacketType)header.PacketId;
        }
    }
}
