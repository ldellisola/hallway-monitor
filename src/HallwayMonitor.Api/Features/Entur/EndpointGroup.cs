using System.Text.Json.Serialization;
using HallwayMonitor.Api.Features.Entur.GetStopDepartures;
using HallwayMonitor.Api.Features.Entur.GetStopId;
using HallwayMonitor.Entur.Models;

namespace HallwayMonitor.Api.Features.Entur;

internal static class EndpointGroup
{
    public static void MapEnturEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("entur")
            .MapGetStopIdEndpoint()
            .MapGetDeparturesEndpoint();
    }
}

[JsonSerializable(typeof(PublicTransportLine[]))]
internal partial class EnturEndpointsSerializerContext : JsonSerializerContext;
