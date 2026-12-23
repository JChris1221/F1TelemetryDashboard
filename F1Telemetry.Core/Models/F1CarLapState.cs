using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Telemetry.Core.Models
{
    public class F1CarLapState
    {
        public ulong LapUid { get;set; }
        public bool IsLapComplete { get; set; }
    }
}
