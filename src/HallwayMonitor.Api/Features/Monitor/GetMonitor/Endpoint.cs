using System.IO.Pipelines;
using HallwayMonitor.Entur.Models;

namespace HallwayMonitor.Api.Features.Monitor.GetMonitor;

internal static class Endpoint
{
    internal static IEndpointRouteBuilder MapGetMonitor(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/", HandleAsync);
        
        Display.AddLine(new PublicTransportLine("73","Hauketo",[DateTimeOffset.Now.AddMinutes(5), DateTimeOffset.Now.AddMinutes(15),DateTimeOffset.Now.AddMinutes(20),DateTimeOffset.Now.AddMinutes(25),DateTimeOffset.Now.AddMinutes(30)]));
        Display.AddLine(new PublicTransportLine("73X","Brenna",[DateTimeOffset.Now.AddMinutes(5), DateTimeOffset.Now.AddMinutes(15),DateTimeOffset.Now.AddMinutes(20),DateTimeOffset.Now.AddMinutes(25),DateTimeOffset.Now.AddMinutes(30)]));
        Display.AddLine(new PublicTransportLine("73","Brenna",[DateTimeOffset.Now.AddMinutes(5), DateTimeOffset.Now.AddMinutes(15),DateTimeOffset.Now.AddMinutes(20),DateTimeOffset.Now.AddMinutes(25),DateTimeOffset.Now.AddMinutes(30)]));
        Display.AddLine(new PublicTransportLine("3","Jerbanetorget",[DateTimeOffset.Now.AddMinutes(1), DateTimeOffset.Now.AddMinutes(4), DateTimeOffset.Now.AddMinutes(10), DateTimeOffset.Now.AddMinutes(12), DateTimeOffset.Now.AddMinutes(15), DateTimeOffset.Now.AddMinutes(20)]));
        return endpoints;
    }

    // private const int Height = 32;
    // private const int Width = 128;

    private static readonly PublicTransportDisplay Display = new();

    // private static readonly bool[,] Display = new bool[Height, Width];
    
    private static async Task HandleAsync(HttpContext httpContext, CancellationToken ct = default)
    {
        
        Display.Refresh();
        
        httpContext.Response.ContentType = "application/octet-stream";
        httpContext.Response.StatusCode = 200;
        
        using var memoryStream = new MemoryStream();
        await using var streamWriter = new BinaryWriter(memoryStream); 
        Display.Serialize(streamWriter);
        httpContext.Response.ContentLength = memoryStream.Length;
        await memoryStream.CopyToAsync(httpContext.Response.Body, ct);
    }
    
    
    
    
}