using F1TelemetryCore.Interfaces.TelemetryDataManager;
using F1TelemetryCore.Models;

namespace F1TelemetryCore.TelemetryData
{
    public class ConsoleTelemetryRecorder : ITelemetryRecorder<F1Packet>
    {
        private readonly TextWriter output;
        private int lapNumber;
        public ConsoleTelemetryRecorder(TextWriter console)
        {
            output = console;
        }

        public bool Save(F1Packet packet, string filePath)
        {
            switch (packet)
            {
                case CarTelemetryPacket carTelemetry:
                    float throttle = carTelemetry.Cars[carTelemetry.header.PlayerCarIndex].Throttle;
                    float brake = carTelemetry.Cars[carTelemetry.header.PlayerCarIndex].Brake;
                    float sessionTime = carTelemetry.header.SessionTime;
                    output.WriteLine($"Lap Number: {lapNumber} Throttle: {throttle} Brake: {brake} SessionTime: {sessionTime}");

                    break;
                case LapTelemetryPacket lapTelemetry:
                    lapNumber = lapTelemetry.Cars[lapTelemetry.header.PlayerCarIndex].CurrentLapNum;
                    break;
                default: break;
            }
            return true;
        }
    }
}
