using F1TelemetryCore.Enums;
using F1TelemetryCore.Interfaces.Udp;
using F1TelemetryCore.Models;
using F1TelemetryCore.Models.Udp;
using System.Buffers.Binary;
using System.Reflection.Metadata.Ecma335;


namespace F1TelemetryCore.Parsers.Udp
{
    /// <summary>
    /// This class parses UDP Packets into F125 Packets. It also determines the type of F1 25 packet from the UDP
    /// </summary>
    public class F125UdpParser : IUdpParser<UdpPacket, F125Packet>
    {
        private const int HeaderSize = 29;

        public F125Packet Parse(UdpPacket udpPacket)
        {
            ArgumentNullException.ThrowIfNull(udpPacket);
            ReadOnlySpan<byte> data = udpPacket.Data;
            
            F125PacketHeader packetHeader = ParseHeader(data);

            switch (GetPacketType(packetHeader))
            {
                case F1PacketType.CarTelemetry:
                    return new F125Packet(packetHeader);
                default:
                    return new F125Packet(packetHeader);
            }
        }

        /// <summary>
        /// Parse packet F1 25 Packet header from UDP Packet. Header packet is up until index 28 of byte[]
        /// </summary>
        /// <param name="data"></param>
        /// <returns>Parsed header from UDP data</returns>
        /// <exception cref="ArgumentException"></exception>
        private F125PacketHeader ParseHeader(ReadOnlySpan<byte> data)
        {
            if (data.Length < HeaderSize)
                throw new ArgumentException(
                    "Invalid F1 packet: header is incomplete."
                );

            ushort packetFormat =
                BinaryPrimitives.ReadUInt16LittleEndian(data[0..2]);

            if (packetFormat != 2025)
                throw new ArgumentException("Unsupported packet format.");

            return new F125PacketHeader(
                PacketFormat: packetFormat,
                GameYear: data[2],
                GameMajorVersion: data[3],
                GameMinorVersion: data[4],
                PacketVersion: data[5],
                PacketId: data[6],
                SessionUID: BinaryPrimitives.ReadUInt64LittleEndian(data[7..15]),
                SessionTime: BinaryPrimitives.ReadSingleLittleEndian(data[15..19]),
                FrameIdentifier: BinaryPrimitives.ReadUInt32LittleEndian(data[19..23]),
                OverallFrameIdentifier: BinaryPrimitives.ReadUInt32LittleEndian(data[23..27]),
                PlayerCarIndex: data[27],
                SecondaryPlayerCarIndex: data[28]
            );
        }

        private F1PacketType GetPacketType(F125PacketHeader header)
        {
            if (!Enum.IsDefined(typeof(F1PacketType), header.PacketId))
                throw new NotSupportedException(
                    $"Unknown F1 packet ID: {header.PacketId}");

            return (F1PacketType)header.PacketId;
        }

        private CarTelemetryPacket ParseCarTelemetryPacket(ReadOnlySpan<byte> data, F125PacketHeader header)
        {
            int carTelemetryDataSize = 60;
            int selfCarIndex = header.PlayerCarIndex;
            int PacketSize = 1352;
            int carsAmount = 22;

            CarTelemetryData[] cars = new CarTelemetryData[22];

            return new CarTelemetryPacket(
                Header: header,
                CarsTelemetry: new CarTelemetryData[1]
            );
        }
    }
}
