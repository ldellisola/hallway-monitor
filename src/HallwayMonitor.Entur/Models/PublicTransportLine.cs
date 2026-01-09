namespace HallwayMonitor.Entur.Models;

public sealed record PublicTransportLine(string Line, string Destination, DateTimeOffset[] Departures);