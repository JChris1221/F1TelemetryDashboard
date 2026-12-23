using System.Buffers.Binary;
using System.Security.Cryptography;


namespace F1Telemetry.Core.Models
{
    /// <summary>
    /// This class keeps track of the state of a single car.
    /// We can take a sort of snapshot of this class to record its data for saving
    /// </summary>
    public class F1CarState
    {
        public int Id { get { return _id; } }
        public string Name { get { return _name; } }
        public int Index { get { return _index; } }
        public F1CarTelemetryState CarTelemetryState { get { return _carTelemetryState; } }
        public F1CarLapState LapState { get { return _lapState; } }

        int _id;
        string _name;
        int _index;
        F1CarTelemetryState _carTelemetryState;
        F1CarLapState _lapState;

        //Car telemetry class for car telemetry data
        public F1CarState(int id, int index)
        {
            
        }

        public void UpdateState(F1Packet packet)
        {
            switch (packet)
            {
                case CarTelemetryPacket carTelemetryPacket:
                    break;
                case LapTelemetryPacket lapTelemetryPacket:
                    UpdateLap(lapTelemetryPacket);
                    break;
                default:break;
            }
        }

        private void UpdateLap(LapTelemetryPacket packet)
        {
            if (IsNewLap(packet))
            {
                _lapState.LapUid = GenerateLapUid();
            }
            
        }

        private bool IsNewLap(LapTelemetryPacket packet)
        {
            return false;
        }

        private ulong GenerateLapUid()
        {
            Span<byte> bytes = stackalloc byte[sizeof(ulong)];

            RandomNumberGenerator.Fill(bytes);

            return BinaryPrimitives.ReadUInt64LittleEndian(bytes);
        }


    }
}
