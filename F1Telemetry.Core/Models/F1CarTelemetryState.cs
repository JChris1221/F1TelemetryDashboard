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
    }
}
