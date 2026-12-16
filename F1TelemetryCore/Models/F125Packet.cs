namespace F1TelemetryCore.Models
{
    public record F125Packet(
        F125PacketHeader header
    );

    public record F125PacketHeader(
        ushort PacketFormat,
        byte GameYear,
        byte GameMajorVersion,
        byte GameMinorVersion,
        byte PacketVersion,
        byte PacketId,
        ulong SessionUID,
        float SessionTime,
        uint FrameIdentifier,
        uint OverallFrameIdentifier,
        byte PlayerCarIndex,
        byte SecondaryPlayerCarIndex
    );

    public sealed record CarTelemetryPacket(
        F125PacketHeader Header,
        CarTelemetryData[] CarsTelemetry
    ) : F125Packet(Header);

    public sealed record CarTelemetryData(
        ushort Speed,
        float Throttle,
        float Steer,
        float Brake,
        byte Clutch,
        sbyte Gear,
        ushort EngineRPM,
        byte Drs,
        byte RevLightsPercent,
        ushort RevLightsBitValue,
        ushort[] BrakesTemperature,
        byte[] TyresSurfaceTemperature,
        byte[] TyresInnerTemperature,
        ushort EngineTemperature,
        float[] TyresPressure,
        byte[] SurfaceType
    );
}
