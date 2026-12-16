using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Telemetry.Core.Interfaces.TelemetryDataManager
{
    public interface IF1TelemetryDataStream<T>
    {
        public IAsyncEnumerable<T> ReadTelemetryPacketsAsync(CancellationToken cancellationToken);
    }
    public interface ITelemetryRecorder<T>
    {
        public bool Save(T data, string filePath);
    }

    public interface ITelemetryLoader<T>
    {
        public T Load();
    }
}
