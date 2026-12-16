namespace F1TelemetryCore.Models
{
    public class F125Packet
    {
        public F125PacketHeader header;
        public CarTelemetryPacket carTelemetryPacket;
        public F125Packet() { 
            header = new F125PacketHeader();
        }

        public byte GameYear { get { return header.GameYear; } }
        public byte GameMajorVersion { get { return header.GameMajorVersion; } }
        public byte GameMinorVersion { get { return header.GameMinorVersion; } }

    }

    public class F125PacketHeader
    {
        public ushort PacketFormat { get; set; }
        public byte GameYear { get; set; }
        public byte GameMajorVersion { get; set; }
        public byte GameMinorVersion { get; set; }
        public byte PacketVersion { get; set; }
        public byte PacketId { get; set; }

        public ulong SessionUid { get; set; }
        public float SessionTime { get; set; }
        public uint FrameIdentifier { get; set; }

        public byte PlayerCarIndex { get; set; }
        public byte SecondaryPlayerCarIndex { get; set; }
    }

    public sealed record CarTelemetryPacket(
     float SessionTime,
     ushort Speed,
     float Throttle,
     float Brake,
     sbyte Steer,
     sbyte Gear,
     ushort EngineRPM
 );
}
