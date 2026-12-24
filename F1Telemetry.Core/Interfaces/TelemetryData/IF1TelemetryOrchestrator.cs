using F1Telemetry.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace F1Telemetry.Core.Interfaces.TelemetryData
{
    public interface IF1TelemetryOrchestrator
    {
        public Task StartAsync(
   [EnumeratorCancellation] CancellationToken cancellationToken);
    }
}
