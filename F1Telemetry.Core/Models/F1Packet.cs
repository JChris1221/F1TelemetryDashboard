namespace F1Telemetry.Core.Models
{
    public record F1Packet(
        F1PacketHeader header
    );

    public record F1PacketHeader(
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

    #region "Car Data"
    public sealed record CarTelemetryPacket(
        F1PacketHeader Header,
        CarTelemetryData[] Cars,
        byte MfdPanelIndex,
        byte MfdPanelIndexSecondaryPlayer,
        sbyte SuggestedGear
    ) : F1Packet(Header);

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

    #endregion

    #region "Lap Data"

    public sealed record LapTelemetryPacket(
        F1PacketHeader Header,
        LapData[] Cars,
        byte TimeTrialPBCarIndex,
        byte TimeTrialRivalCarIndex
    ) : F1Packet(Header);

    public sealed record LapData(
        uint LastLapTimeInMs,
        uint CurrentLapTimeInMs,
        ushort Sector1TimeMsPart,
        byte Sector1TimeMinutesPart,
        ushort Sector2TimeMsPart,
        byte Sector2TimeMinutesPart,
        ushort DeltaToCarInFrontMsPart,
        byte DeltaToCarInFrontMinutesPart,
        ushort DeltaToRaceLeaderMsPart,
        byte DeltaToRaceLeaderMinutesPart,
        float LapDistance,
        float TotalDistance,
        float SafetyCarDelta,
        byte CarPosition,
        byte CurrentLapNum,
        byte PitStatus,
        byte NumPitStops,
        byte Sector,
        byte CurrentLapInvalid,
        byte Penalties,
        byte TotalWarnings,
        byte CornerCuttingWarnings,
        byte NumUnservedDriveThroughPens,
        byte NumUnservedStopGoPens,
        byte GridPosition,
        byte DriverStatus,
        byte ResultStatus,
        byte PitLaneTimerActive,
        ushort PitLaneTimeInLaneInMs,
        ushort PitStopTimerInMs,
        byte PitStopShouldServePen,
        float SpeedTrapFastestSpeed,
        byte SpeedTrapFastestLap
    );
    #endregion
}
