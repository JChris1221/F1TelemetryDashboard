using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1TelemetryCore.Interfaces.Udp
{
    internal interface IUdpParser<T, U>
    {
        public U Parse(T message);
    }
}
