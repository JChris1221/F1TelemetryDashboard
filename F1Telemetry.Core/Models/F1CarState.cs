using System.Buffers.Binary;
using System.Security.Cryptography;


namespace F1Telemetry.Core.Models
{
    /// <summary>
    /// This record keeps track of the state of a single car.
    /// We can take a sort of snapshot of this record to record its data for saving
    /// </summary>
    public record F1CarState (
        int Id,
        string Name,
        int Index,
        F1CarTelemetryState CarTelemetryState,
        F1CarLapState LapState
    );
}
