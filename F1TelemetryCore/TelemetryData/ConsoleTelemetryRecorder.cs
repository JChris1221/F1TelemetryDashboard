using F1TelemetryCore.Interfaces.TelemetryDataManager;
using F1TelemetryCore.Models;

namespace F1TelemetryCore.TelemetryData
{
    public class ConsoleTelemetryRecorder : ITelemetryRecorder<F125Packet>
    {
        private readonly TextWriter output;
        public ConsoleTelemetryRecorder(TextWriter console)
        {
            output = console;
        }

        public bool Save(F125Packet packet, string filePath)
        {
            output.WriteLine($"Game Year: {packet.header.GameYear.ToString()} Major Version: {packet.header.GameMajorVersion.ToString()} Minor Version {packet.header.GameMinorVersion.ToString()}");
            return true;
        }
    }
}
