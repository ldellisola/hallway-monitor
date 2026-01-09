using HallwayMonitor.Api.Features.Monitor.GetMonitor;

namespace HallwayMonitor.Api.Features.Monitor;

internal static class MonitorEndpoints
{
    public static void MapMonitorEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("monitor")
            .MapGetMonitor();
    }
}