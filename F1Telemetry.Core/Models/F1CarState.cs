using System.Buffers.Binary;
using System.Security.Cryptography;


namespace F1Telemetry.Core.Models
{
    /// <summary>
    /// This class keeps track of the state of a single car.
    /// We can take a sort of snapshot of this class to record its data for saving using the ToRecord method.
    /// </summary>
    public class F1CarState
    {
       
        public F1CarTelemetryState TelemetryState { get { return _telemetryState; } }
        public F1CarLapState LapState { get { return _lapState; } }
        public int Id { get { return _id; } }
        public int Index { get { return _index; } }
        public string Name { get { return _name; } }

        private int _id;
        private string _name;
        private int _index;
        private F1CarTelemetryState _telemetryState;
        private F1CarLapState _lapState;
        public F1CarState(int id, int index, string name)
        {
            _id = id;
            _index = index;
            _name = name;
            _telemetryState = new F1CarTelemetryState();
            _lapState = new F1CarLapState();
        }

        public void UpdateState(F1Packet packet)
        {
            switch (packet)
            {
                case CarTelemetryPacket carTelemetryPacket:
                    UpdateCar(carTelemetryPacket);
                    break;
                case LapTelemetryPacket lapTelemetryPacket:
                    UpdateLap(lapTelemetryPacket);
                    break;
                default:break;
            }
        }

        private void UpdateCar(CarTelemetryPacket packet)
        {
            _telemetryState.Brake = packet.Cars[_index].Brake;
            _telemetryState.Throttle = packet.Cars[_index].Throttle;
            _telemetryState.Speed = packet.Cars[_index].Speed;
            _telemetryState.EngineRPM = packet.Cars[_index].EngineRPM;
            return;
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

        public F1CarStateRecord ToRecord()
        {
            return new F1CarStateRecord(
                _id,
                _index,
                _name,
                _telemetryState.ToRecord(),
                _lapState.ToRecord()
            );
        }
    }

    public record F1CarStateRecord (
        int Id,
        int Index,
        string Name,
        F1CarTelemetryStateRecord TelemetryStateRecord,
        F1CarLapStateRecord LapStateRecord
    );
}
