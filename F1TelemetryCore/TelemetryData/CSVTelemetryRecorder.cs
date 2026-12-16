using F1TelemetryCore.Interfaces.TelemetryDataManager;
using F1TelemetryCore.Models;

namespace F1TelemetryCore.TelemetryData 
{ 
    internal class CSVTelemetryRecorder : ITelemetryRecorder<F125Packet>
    {
        public bool Save(F125Packet packet, string filePath)
        {
            return true;
        }
    }
}
