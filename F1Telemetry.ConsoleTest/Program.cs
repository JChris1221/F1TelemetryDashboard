// See https://aka.ms/new-console-template for more information
using F1TelemetryConsoleTest.Services;
using F1Telemetry.Core.Models;
using F1Telemetry.Core.Parsers.Udp;
using F1Telemetry.Core.TelemetryData;
using F1Telemetry.Core.Udp;
using System.Diagnostics;
using System.Net;


ConsoleDisplayStateManager console = new ConsoleDisplayStateManager(Console.Out);

UdpListener udpListener = new UdpListener(IPAddress.Parse("127.0.0.1"), 22027);
F125UdpParser parser = new F125UdpParser();

F1TelemetryDataStream telemetryStream = new F1TelemetryDataStream(udpListener, parser);

Debug.WriteLine($"Listening");

using var cts = new CancellationTokenSource();

Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

while (true)
{
    await foreach (F1Packet f1Packet in telemetryStream.ReadTelemetryPacketsAsync(cts.Token))
    {
        console.ProcessPacket(f1Packet);
        console.PrintState();
    }
    
}


