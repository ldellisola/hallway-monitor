using HallwayMonitor.Entur.Models;

namespace HallwayMonitor.Api.Features.Monitor;

public class PublicTransportDisplay() : Display(32,128)
{
    private List<LineDisplay> PublicTransportLines { get; set; } = [];


    public void AddLine(PublicTransportLine publicTransportLine)
    {
        PublicTransportLines.Add(new(publicTransportLine, Cols));
    }


    public void Refresh()
    {
        ClearScreen();
        for (var i = 0; i < PublicTransportLines.Count; i++)
        {
            PublicTransportLines[i].Refresh();
            PublicTransportLines[i].WriteTo(this, new Position(1 + i * (CharacterSprites.Height + 3),0));
        }
    }

}