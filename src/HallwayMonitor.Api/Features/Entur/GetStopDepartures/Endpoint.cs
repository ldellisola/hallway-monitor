using HallwayMonitor.Entur;
using HallwayMonitor.Entur.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace HallwayMonitor.Api.Features.Entur.GetStopDepartures;

public static class Endpoint
{
    internal static IEndpointRouteBuilder MapGetDeparturesEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/stop/{id}/departures", HandleAsync);
        return endpoints;
    }
    
    private static async Task<Ok<PublicTransportLine[]>> HandleAsync(EnturClient client, string id, string transportationMode)
    {
        var lines = await client.GetPublicTransportLinesWithDeparture(id, transportationMode);
        return TypedResults.Ok(lines);
    }
}