using HallwayMonitor.Entur;
using Microsoft.AspNetCore.Http.HttpResults;

namespace HallwayMonitor.Api.Features.Entur.GetStopId;

internal static class Endpoint
{
    internal static IEndpointRouteBuilder MapGetStopIdEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("stop-id", HandleAsync);
        return endpoints;
    }
    
    
    private static async Task<Ok<string>> HandleAsync (EnturClient client,string name, string type)
    {
        var id = await client.GetStopId(name, type);
        return TypedResults.Ok(id[0]);
    }
}