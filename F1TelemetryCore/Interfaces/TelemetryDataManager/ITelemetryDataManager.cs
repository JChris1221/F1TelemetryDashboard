using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1TelemetryCore.Interfaces.TelemetryDataManager
{
    public interface ITelemetryDataManager
    {
        public Task StartListenAsync(CancellationToken cancellationToken);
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
