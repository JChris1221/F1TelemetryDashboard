using F1TelemetryCore.Interfaces.TelemetryDataManager;
using F1TelemetryCore.Models;

namespace F1TelemetryCore.TelemetryData 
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
