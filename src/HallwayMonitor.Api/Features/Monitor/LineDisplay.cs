using System.Diagnostics;
using HallwayMonitor.Entur.Models;

namespace HallwayMonitor.Api.Features.Monitor;

public class LineDisplay(PublicTransportLine line, int cols) : Display(CharacterSprites.Height, cols)
{

    // Line Descption
    // 15px line number | 2px space | 79px destination | 2px space | 30px departures
    public void Refresh()
    {
        ClearScreen();
        WriteLineNumber();
        WriteDestination();
        WriteDepartures();
    }

    private void WriteLineNumber()
    {
        var textLength = line.Line.GetSizeInPixels();
        var padding = 15 - textLength;
        Debug.Assert(padding >= 0,"Padding must be 0 or positive");
        Write(line.Line, new(0, padding),WriteMode.Normal);
    }

    private void WriteDestination()
    {
        Write(line.Destination, new Position(0,15+2),WriteMode.Normal);
    }

    private void WriteDepartures()
    {
        var departures = line.Departures
            .Order()
            .Select(t=> t - DateTime.Now )
            .Where(t=> t.TotalSeconds > 0)
            .Take(2)
            .Select(t=> $"{t.TotalMinutes:F0}m")
            .ToArray();
        
        var pos = Write(departures[0], new Position(0,15+2+79+2),WriteMode.Normal);
        Write(departures[1], pos with {Col = pos.Col + 2},WriteMode.Normal);
        
        
    }
}