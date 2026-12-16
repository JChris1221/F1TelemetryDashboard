using F1Telemetry.Core.Interfaces.TelemetryDataManager;
using F1Telemetry.Core.Models;

namespace F1Telemetry.Core.TelemetryData 
{ 
    internal class CSVTelemetryRecorder : ITelemetryRecorder<F1Packet>
    {
        public bool Save(F1Packet packet, string filePath)
        {
            switch (packet)
            {
                case CarTelemetryPacket carTelemetry:
                    break;
                default: break;
            }
            return true;
        }
    }
}
