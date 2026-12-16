using F1Telemetry.Core.Models;
using System.Diagnostics;

namespace F1TelemetryConsoleTest.Services
{
    internal class ConsoleDisplayStateManager
    {
        int lapNumber;
        ulong sessionUID;
        float throttle;
        float brake;

        private readonly TextWriter output;

        public ConsoleDisplayStateManager(TextWriter output)
        {
            this.output = output;
        }
        public void ProcessPacket(F1Packet packet)
        {
            switch (packet) {
                case CarTelemetryPacket carTelemetry:
                    throttle = carTelemetry.Cars[carTelemetry.header.PlayerCarIndex].Throttle;
                    brake = carTelemetry.Cars[carTelemetry.header.PlayerCarIndex].Brake;
                    break;
                case LapTelemetryPacket lapTelemetry:
                    lapNumber = lapTelemetry.Cars[lapTelemetry.header.PlayerCarIndex].CurrentLapNum;
                    break;
                default: break;

            }
            sessionUID = packet.header.SessionUID;
        }

        public void PrintState()
        {
            output.WriteLine($"Lap Number: {lapNumber} SessionUID: {sessionUID}");

            output.Write("Brake:");

            for (int x = 0; x < MapToIntEqual(brake) ; x++)
            {
                output.Write("#");
            }
            output.Write('\n');

            output.Write("Throttle:");
            for (int x = 0; x < MapToIntEqual(throttle); x++)
            {
                output.Write("#");
            }
            output.Write('\n');
        }

        private int MapToIntEqual(float value)
        {
            float clamped = Math.Clamp(value, 0.0f, 1.0f);
            return Math.Min((int)(clamped * 11.0f), 10);
        }
    }
}
