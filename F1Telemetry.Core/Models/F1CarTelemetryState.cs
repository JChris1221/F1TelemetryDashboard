using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Telemetry.Core.Models
{
    public class F1CarTelemetryState
    {
        public ushort Speed { get; set; }
        public float Throttle { get; set; }
        public float Brake { get; set; }
        public float Steer { get; set; }
        public byte Clutch { get; set; }
        public sbyte Gear { get; set; }
        public ushort EngineRPM { get; set; }
        public byte Drs { get; set; }
        public byte RevLightsPercent { get; set; }
        public ushort RevLightsBitValue { get; set; }
        public ushort[] BrakesTemperature { get; set; }
        public byte[] TyresSurfaceTemperature { get; set; }
        public byte[] TyresInnerTemperature { get; set; }
        public ushort EngineTemperature { get; set; }
        public float[] TyresPressure { get; set; }
        public byte[] SurfaceType { get; set; }

        public F1CarTelemetryState()
        {
            BrakesTemperature = new ushort[4];
            TyresSurfaceTemperature = new byte[4];
            TyresInnerTemperature = new byte[4];
            TyresPressure = new float[4];
            SurfaceType = new byte[4];
        }

        public F1CarTelemetryStateRecord ToRecord()
        {
            return new F1CarTelemetryStateRecord(
               Speed,
               Throttle,
               Brake,
               Steer,
               Clutch,
               Gear,
               EngineRPM,
               Drs,
               RevLightsPercent,
               RevLightsBitValue,
               new WheelData<ushort>(
                    BrakesTemperature[0],
                    BrakesTemperature[1],
                    BrakesTemperature[2],
                    BrakesTemperature[3]),
               new WheelData<byte>(
                    TyresSurfaceTemperature[0],
                    TyresSurfaceTemperature[1],
                    TyresSurfaceTemperature[2],
                    TyresSurfaceTemperature[3]),
               new WheelData<byte>(
                    TyresInnerTemperature[0],
                    TyresInnerTemperature[1],
                    TyresInnerTemperature[2],
                    TyresInnerTemperature[3]),
               EngineTemperature,
               new WheelData<float>(
                    TyresPressure[0],
                    TyresPressure[1],
                    TyresPressure[2],
                    TyresPressure[3]),
               new WheelData<byte>(
                    SurfaceType[0],
                    SurfaceType[1],
                    SurfaceType[2],
                    SurfaceType[3])
            );
        }
    }

    public sealed record F1CarTelemetryStateRecord(
        ushort Speed,
        float Throttle,
        float Brake,
        float Steer,
        byte Clutch,
        sbyte Gear,
        ushort EngineRPM,
        byte Drs,
        byte RevLightsPercent,
        ushort RevLightsBitValue,
        WheelData<ushort> BrakesTemperature,
        WheelData<byte> TyresSurfaceTemperature,
        WheelData<byte> TyresInnerTemperature,
        ushort EngineTemperature,
        WheelData<float> TyresPressure,
        WheelData<byte> SurfaceType
    );

    public readonly record struct WheelData<T>(
        T RearLeft,
        T RearRight,
        T FrontLeft,
        T FrontRight
    );
}
